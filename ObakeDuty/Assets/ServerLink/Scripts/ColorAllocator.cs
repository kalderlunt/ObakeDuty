using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace ServerLink
{
    public class ColorAllocator : NetworkBehaviour
    {
        public static ColorAllocator instance;
        
        private readonly Dictionary<ulong, Color> colorsAssigned = new();
        
        private void Awake()
        {
            if (instance && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            instance = this;
            //DontDestroyOnLoad(gameObject);
        }

        public override void OnNetworkSpawn()
        {
            if (!IsServer) 
                enabled = false;
            
            NetworkManager.OnClientDisconnectCallback += OnClientDisconnected;
        }
        
        public override void OnNetworkDespawn()
        {
            if (IsServer)
            {
                NetworkManager.OnClientDisconnectCallback -= OnClientDisconnected;
            }
        }
        
        public Color AssignNewColor(ulong clientId)
        {
            Color potentialColor;
            
            int attempts = 0;

            do
            {
                potentialColor = Color.HSVToRGB(Random.value, 1f, 1f);
                attempts++;
                //Debug.Log($"{attempts} - Trying color {potentialColor} for client {clientId}");
            } 
            while (colorsAssigned.ContainsValue(potentialColor) && attempts <= 10);
            
            
            colorsAssigned.Add(clientId, potentialColor);
            return potentialColor;
        }
        
        public void ReleaseColor(ulong clientId)
        {
            if (!colorsAssigned.ContainsKey(clientId))
                return;
            
            colorsAssigned.Remove(clientId);
        }
        
        private static bool Approximately(Color a, Color b)
            => Mathf.Approximately(a.r, b.r) && Mathf.Approximately(a.g, b.g) 
                                             && Mathf.Approximately(a.b, b.b) && Mathf.Approximately(a.a, b.a);
        
        private void OnClientDisconnected(ulong clientId)
        {
            ReleaseColor(clientId);
        }
    }
}