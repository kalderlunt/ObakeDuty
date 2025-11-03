using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ObakeDuty.Network.RoomManager
{
    class Req
    {
        public string op { get; set; }
        public string id { get; set; }
    }
    
    class Program
    {
        const int ListenPort = 58070;
        const string LogsDir = "/srv/obakeduty/logs";

        static async Task<string> StartRoomAndGetJoinCodeAsync(string id)
        {
            Directory.CreateDirectory(LogsDir);

            // Démarre le service systemd associé à cette room
            var psi = new ProcessStartInfo("systemctl", $"start obakeduty-room@{id}")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            Process.Start(psi)?.WaitForExit(2000);

            string log = Path.Combine(LogsDir, $"room-{id}.log");

            // Attend la création du log
            for (int i = 0; i < 50 && !File.Exists(log); i++)
                await Task.Delay(100);

            using var fs = new FileStream(log, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var sr = new StreamReader(fs, Encoding.UTF8);
            sr.BaseStream.Seek(0, SeekOrigin.End);

            DateTime t0 = DateTime.UtcNow;
            while ((DateTime.UtcNow - t0).TotalSeconds < 30)
            {
                string line = await sr.ReadLineAsync();
                if (line == null)
                {
                    await Task.Delay(200);
                    continue;
                }

                int i = line.IndexOf("JOIN_CODE=");
                if (i >= 0)
                {
                    string code = line[(i + "JOIN_CODE=".Length)..].Trim();
                    if (!string.IsNullOrEmpty(code))
                        return code;
                }
            }

            throw new Exception("Timeout: aucun JOIN_CODE trouvé dans le log de la room");
        }

        static async Task HandleClientAsync(TcpClient client)
        {
            using (client)
            using (var stream = client.GetStream())
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            using (var writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true })
            {
                try
                {
                    string? line = await reader.ReadLineAsync();
                    if (string.IsNullOrWhiteSpace(line)) return;

                    JObject json;
                    try
                    {
                        json = JObject.Parse(line);
                    }
                    catch (Exception)
                    {
                        await writer.WriteLineAsync("{\"ok\":false,\"err\":\"json_parse_error\"}"); return;
                    }

                    string op = json.Value<string>("op") ?? "";
                    string id = json.Value<string>("id") ?? "";

                    switch (op)
                    {
                        case "create":
                            string roomId = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
                            string code = await StartRoomAndGetJoinCodeAsync(roomId);
                            await writer.WriteLineAsync(JsonConvert.SerializeObject(new { ok = true, id = roomId, code }));
                            break;

                        case "close":
                            if (string.IsNullOrEmpty(id))
                            {
                                await writer.WriteLineAsync("{\"ok\":false,\"err\":\"missing_id\"}");
                                break;
                            }
                            Process.Start("systemctl", $"stop obakeduty-room@{id}");
                            await writer.WriteLineAsync("{\"ok\":true}");
                            break;

                        default:
                            await writer.WriteLineAsync("{\"ok\":false,\"err\":\"unknown_op\"}");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"[ERR] {ex}");
                    var err = new { ok = false, err = "exception", msg = ex.Message };
                    await writer.WriteLineAsync(JsonConvert.SerializeObject(err));
                }
            }
        }

        static async Task RunServerAsync()
        {
            TcpListener listener = new TcpListener(IPAddress.Any, ListenPort);
            listener.Start();
            
            Console.WriteLine($"[RoomManager] Listening on port {ListenPort}...");

            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                _ = Task.Run(() => HandleClientAsync(client));
            }
        }

        static async Task Main()
        {
            try
            {
                await RunServerAsync();
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"[FATAL] {e}");
            }
        }
    }
}