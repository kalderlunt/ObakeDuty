using System.Text;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

// -> Kestrel en socket Unix
builder.WebHost.ConfigureKestrel(k =>
{
    // crée /run/obakeduty si besoin (ou gère-le via systemd, cf. plus bas)
    var socketPath = "/run/obakeduty/roommanager.sock";
    Directory.CreateDirectory("/run/obakeduty");
    k.ListenUnixSocket(socketPath);
});

var app = builder.Build();

string port     = Environment.GetEnvironmentVariable("OBAKERM_PORT") ?? "58070";
string serverBinary = Environment.GetEnvironmentVariable("OBAKERM_SERVER_BIN")
                      ?? "/srv/obakeduty/data/server/obakeduty_server.x86_64";

var psi = new ProcessStartInfo();

// --- NEW: si c’est un script .sh, on passe par bash -lc ---
if (serverBinary.EndsWith(".sh", StringComparison.OrdinalIgnoreCase))
{
    psi.FileName = "/bin/bash";
    psi.ArgumentList.Add("-lc");
    psi.ArgumentList.Add(serverBinary);
}
else
{
    psi.FileName = serverBinary;
    psi.ArgumentList.Add("-batchmode");
    psi.ArgumentList.Add("-nographics");
}

// communes
psi.RedirectStandardOutput = true;
psi.RedirectStandardError  = true;
psi.UseShellExecute = false;
psi.CreateNoWindow = true;

// (facultatif) traces utilitaires
Console.WriteLine($"[DEBUG] Starting: {psi.FileName} {string.Join(" ", psi.ArgumentList)}");

string logsDir  = Environment.GetEnvironmentVariable("OBAKERM_LOGDIR") ?? "/srv/obakeduty/logs/rooms";

Directory.CreateDirectory(logsDir);

app.MapGet("/health", () => Results.Json(new { status = "ok" }));

app.MapPost("/rooms", async (HttpContext request) =>
{
    if (request.Request.Query.ContainsKey("dry"))
    {
        var roomDry = Guid.NewGuid().ToString("N");
        var joinDry = "TEST" + Random.Shared.Next(100000, 999999);
        return Results.Json(new { ok = true, roomId = roomDry, pid = 0, joinCode = joinDry });
    }
    
    // Prépare l’ID de room et le log path
    var roomId = Guid.NewGuid().ToString("N");
    var logPath = Path.Combine(logsDir, $"{roomId}.log");

    // Timeout d’attente du JOIN_CODE (secondes)
    const int WAIT_SECONDS = 1;

    // Variables d’environnement à transmettre au process serveur
    var envVars = new Dictionary<string, string?>
    {
        ["OBK_ROOM_ID"]          = roomId,
        ["UGS_PROJECT_ID"]       = Environment.GetEnvironmentVariable("UGS_PROJECT_ID"),
        ["UGS_ENV_ID"]           = Environment.GetEnvironmentVariable("UGS_ENV_ID") ?? "production",
        ["UGS_SERVER_KEY_ID"]    = Environment.GetEnvironmentVariable("UGS_SERVER_KEY_ID"),
        ["UGS_SERVER_KEY_SECRET"]= Environment.GetEnvironmentVariable("UGS_SERVER_KEY_SECRET")
    };

    // Lance le process et capture le JOIN_CODE
    try
    {
        var (ok, pid, joinCode, fullLog, err) = await StartServerAndGetJoinCodeAsync(serverBinary, envVars, WAIT_SECONDS);

        // Écrit le log complet de la room
        try { await File.WriteAllTextAsync(logPath, fullLog, Encoding.UTF8); }
        catch (Exception exLog) { Console.Error.WriteLine($"[LOG_WRITE_FAIL] {logPath} :: {exLog}"); }

        if (!ok)
            return Results.Json(new { ok = false, err = err ?? "unknown" }, statusCode: 500);

        return Results.Json(new { ok = true, roomId, pid, joinCode });
    }
    catch (Exception ex)
    {
        // En cas de plantage imprévu
        var fail = $"fatal: {ex.GetType().Name}: {ex.Message}";
        try { await File.WriteAllTextAsync(logPath, fail, Encoding.UTF8); } catch {}
        return Results.Json(new { ok = false, err = fail }, statusCode: 500);
    }
});

//app.Run($"http://0.0.0.0:{port}");
app.Run();


// ===================== Helpers =====================

static async Task<(bool ok, int pid, string joinCode, string fullLog, string? err)>
    StartServerAndGetJoinCodeAsync(string serverBinary,
                                   IDictionary<string, string?> envVars,
                                   int waitSeconds)
{
    if (!File.Exists(serverBinary))
        return (false, 0, "", "", $"server binary not found: {serverBinary}");

    var psi = new ProcessStartInfo
    {
        FileName = serverBinary,
        // Unity headless : -batchmode -nographics
        ArgumentList = { "-batchmode", "-nographics" },
        RedirectStandardOutput = true,
        RedirectStandardError  = true,
        UseShellExecute = false,
        CreateNoWindow = true
    };

    foreach (var kv in envVars)
    {
        if (kv.Value is not null)
            psi.Environment[kv.Key] = kv.Value!;
    }

    var proc = new Process { StartInfo = psi, EnableRaisingEvents = true };
    var sb   = new StringBuilder();
    var tcsJoin = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);

    void OnOut(object? s, DataReceivedEventArgs e)
    {
        if (e.Data is null) return;
        sb.AppendLine(e.Data);

        // Convention: le serveur écrit exactement "JOIN_CODE:XXXXXX"
        if (e.Data.StartsWith("JOIN_CODE:"))
        {
            var code = e.Data.Substring("JOIN_CODE:".Length).Trim();
            if (!string.IsNullOrWhiteSpace(code))
                tcsJoin.TrySetResult(code);
        }
    }

    void OnErr(object? s, DataReceivedEventArgs e)
    {
        if (e.Data is null) return;
        sb.AppendLine("[ERR] " + e.Data);
    }

    proc.OutputDataReceived += OnOut;
    proc.ErrorDataReceived  += OnErr;

    try
    {
        if (!proc.Start())
            return (false, 0, "", sb.ToString(), "cannot start process");

        proc.BeginOutputReadLine();
        proc.BeginErrorReadLine();

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(waitSeconds));
        try
        {
            using (cts.Token.Register(() => tcsJoin.TrySetCanceled(), useSynchronizationContext: false))
            {
                var join = await tcsJoin.Task;
                return (true, proc.Id, join, sb.ToString(), null);
            }
        }
        catch (TaskCanceledException)
        {
            try { if (!proc.HasExited) proc.Kill(entireProcessTree: true); } catch {}
            return (false, proc.Id, "", sb.ToString(), "Timeout: pas de JoinCode depuis le serveur Unity.");
        }
    }
    catch (Exception ex)
    {
        try { if (!proc.HasExited) proc.Kill(entireProcessTree: true); } catch {}
        sb.AppendLine("[FATAL] " + ex);
        return (false, 0, "", sb.ToString(), ex.Message);
    }
    finally
    {
        proc.OutputDataReceived -= OnOut;
        proc.ErrorDataReceived  -= OnErr;
    }
}
