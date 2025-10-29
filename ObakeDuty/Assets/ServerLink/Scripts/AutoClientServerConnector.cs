using System.Collections;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace ServerLink
{
    [DefaultExecutionOrder(-10000)]
    public class AutoClientServerConnector : MonoBehaviour
    {
        [SerializeField] string serverIP = "kalderlunt.ddns.net"; // ou IP publique
        [SerializeField] ushort port = 7777;

        void Start() => StartCoroutine(DelayedStart());

        IEnumerator DelayedStart()
        {
            // Laisse Unity finir d'initialiser les composants
            yield return null;

            var nm = NetworkManager.Singleton;
            if (nm == null)
            {
                Debug.LogError("[Bootstrap] Aucun NetworkManager détecté !");
                yield break;
            }

            var transport = nm.GetComponent<UnityTransport>();
            if (transport == null)
            {
                Debug.LogError("[Bootstrap] Aucun UnityTransport sur le NetworkManager !");
                yield break;
            }

            // Petit délai pour éviter les NRE internes
            yield return new WaitForSeconds(0.5f);

            if (Application.isBatchMode)
            {
                transport.SetConnectionData("0.0.0.0", port, "0.0.0.0");
                Debug.Log($"[Bootstrap] (Server) Listening on 0.0.0.0:{port}");
                nm.StartServer();
                Debug.Log("[Bootstrap] Server started ✅");
            }
            else
            {
                IPAddress ipv4 = Dns.GetHostAddresses(serverIP)
                    .FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork);
                
                transport.SetConnectionData(ipv4.ToString(), port);

                Debug.Log($"[Bootstrap] (Client) Connecting to {serverIP}:{port}");
                nm.StartClient();
                Debug.Log("[Bootstrap] Client started ✅");
            }
        }
        
        
        /*void Start()
        {
            Debug.Log($"AutoClientServerConnector starting (batch={Application.isBatchMode}, pid={Process.GetCurrentProcess().Id})");
            
            // Si la build est lancée en batchmode (headless), on ne démarre pas le client.
            if (Application.isBatchMode)
            {
                NetworkManager.Singleton.StartServer();
                Debug.Log("AutoClientServerConnector started");
            }
            else
            {
                UnityTransport transport = (UnityTransport)NetworkManager.Singleton.NetworkConfig.NetworkTransport;
                transport.SetConnectionData(serverIP, port);
                NetworkManager.Singleton.StartClient();
                Debug.Log("AutoClientServerConnector started (client)");
            }
        }*/
    }
}