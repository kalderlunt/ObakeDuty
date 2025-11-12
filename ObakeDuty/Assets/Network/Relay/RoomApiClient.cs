using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace Network.Relay
{
    public class RoomApiClient
    {
        private class CreateResp
        {
            public bool ok { get; set; }
            public string code { get; set; }
            public string err { get; set; }
        }

        
        public static async Task<(bool ok, string code, string err)> CreateOnServerAsync(string host, int port)
        {
            try
            {
                using (var client = new TcpClient())
                {
                    await client.ConnectAsync(host, port).ConfigureAwait(false);

                    using (NetworkStream stream = client.GetStream())
                    {
                        // 1) Écrire la requête
                        using (StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false), 1024, false))
                        {
                            writer.AutoFlush = true;
                            await writer.WriteLineAsync("{\"op\":\"create\"}").ConfigureAwait(false);
                        } // writer fermé (le stream reste utilisable)

                        // 2) Lire la réponse
                        using (StreamReader reader = new StreamReader(stream, Encoding.UTF8, false, 1024, false))
                        {
                            string line = await reader.ReadLineAsync().ConfigureAwait(false);
                            if (string.IsNullOrWhiteSpace(line))
                                return (false, "", "empty");

                            CreateResp resp = JsonConvert.DeserializeObject<CreateResp>(line);
                            
                            if (resp == null)
                                return (false, "", "invalid_json");

                            if (!resp.ok)
                                return (false, "", string.IsNullOrEmpty(resp.err) ? "err" : resp.err);

                            return (true, resp.code ?? "", "");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, "", ex.Message);
            }
        }
    }
}