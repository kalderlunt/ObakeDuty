//using UnityNpgsql;
using System;
using System.Threading.Tasks;
using UnityEngine;

public class PingDb : MonoBehaviour
{
    /*async void Start()
    {
        // Essaie d’abord via var d’env (service systemd), sinon fallback direct :
        var cs = Environment.GetEnvironmentVariable("OBAKEDUTY_CS")
                 ?? "Host=127.0.0.1;Port=5432;Database=obakeduty;Username=obakeduty;Password=****;Pooling=true;Maximum Pool Size=50;SSL Mode=Disable;";

        try
        {
            await using var conn = new NpgsqlConnection(cs);
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand("SELECT version()", conn);
            var v = (string)await cmd.ExecuteScalarAsync();
            Debug.Log($"[DB] OK: {v}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[DB] ERREUR: {ex}");
        }
    }*/
}
