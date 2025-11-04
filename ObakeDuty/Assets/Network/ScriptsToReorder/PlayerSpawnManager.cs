using Unity.Netcode;
using UnityEngine;

namespace ObakeDuty.Network
{
    public class PlayerSpawnManager : MonoBehaviour
    {
        [Header("Conteneur pour ranger les joueurs")]
        [SerializeField] private NetworkObject playersContainer;
        
        [Header("Points de spawn (optionnels)")]
        [SerializeField] private Transform[] spawnPoints;
        
        private int nextSpawnIndex = 0;
        
        private void OnEnable()
        {
            if (NetworkManager.Singleton == null) 
                return;
            
            NetworkManager.Singleton.OnServerStarted += OnServerStarted;
            NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        }

        private void OnDisable()
        {
            if (NetworkManager.Singleton == null)
                return;
            
            NetworkManager.Singleton.OnServerStarted -= OnServerStarted;
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
        }

        private void OnServerStarted()
        {
            if (!NetworkManager.Singleton.IsServer || NetworkManager.Singleton.LocalClientId == 0) 
                return;
            
            ulong clientId = NetworkManager.Singleton.LocalClientId;
            OnClientConnected(clientId);
        }

        private void OnClientConnected(ulong clientId)
        {
            if (!NetworkManager.Singleton.IsServer)
                return;

            if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(clientId, out NetworkClient client))
                return;

            NetworkObject clientObj = client.PlayerObject;
            
            if (clientObj == null)
                return;
            
            Vector3 spawnPos = Vector3.zero;
            Quaternion spawnRot = Quaternion.identity;

            if (spawnPoints.Length > 0)
            {
                Transform spawnPoint = spawnPoints[nextSpawnIndex %  spawnPoints.Length];
                nextSpawnIndex++;
                
                spawnPos = spawnPoint.position;
                spawnRot = spawnPoint.rotation;
            }
            
            Transform clientTransform = clientObj.transform;
            clientTransform.SetPositionAndRotation(spawnPos, spawnRot);

            if (playersContainer == null) 
                return;
            
            clientObj.TrySetParent(playersContainer, true);
        }
    }
}