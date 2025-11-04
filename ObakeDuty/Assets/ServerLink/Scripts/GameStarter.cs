using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

namespace ServerLink
{
    public class GameStarter : MonoBehaviour
    {
        [SerializeField] private ushort port = 7777;

        public void StartHost()
        {
            var utp = NetworkManager.Singleton.GetComponent<UnityTransport>();
            utp.SetConnectionData("0.0.0.0", port, "0.0.0.0");
            NetworkManager.Singleton.StartHost();
            //Debug.Log($"Host lancé sur UDP {port}");
        }

        public void StartClient(string ip = "127.0.0.1")
        {
            var utp = NetworkManager.Singleton.GetComponent<UnityTransport>();
            utp.SetConnectionData(ip, port);
            NetworkManager.Singleton.StartClient();
            //Debug.Log($"Client -> {ip}:{port}");
        }
    }
}