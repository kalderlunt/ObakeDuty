using Unity.Netcode;
using UnityEngine;

namespace ObakeDuty.Network.Core
{
    /// <summary>
    /// Simple log of connection events (connect, disconnect, etc).
    /// </summary>
    public class ConnectionEvents : MonoBehaviour
    {
        private void Start()
        { 
            NetworkManager nm = NetworkManager.Singleton;
            nm.OnClientConnectedCallback += OnClientConnected;
            nm.OnClientDisconnectCallback += OnClientDisconnected;
        }

        private void OnDestroy()
        {
            NetworkManager nm = NetworkManager.Singleton;
            
            if (nm == null)
                return;
            nm.OnClientConnectedCallback -= OnClientConnected;
            nm.OnClientDisconnectCallback -= OnClientDisconnected;
        }
        
        private void OnClientConnected(ulong clientId)
        {
            //Debug.Log($"[NETWORK] Client connected: {clientId}");
        }
        
        private void OnClientDisconnected(ulong clientId)
        {
            //Debug.Log($"[NETWORK] Client disconnected: {clientId}");
        }
    }
}