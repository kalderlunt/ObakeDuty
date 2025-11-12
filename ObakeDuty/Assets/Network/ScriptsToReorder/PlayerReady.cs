using Unity.Netcode;
using Unity.Services.Lobbies.Models;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ObakeDuty.Network
{
    public class PlayerReady : NetworkBehaviour
    {
        [Header("Container & Spawns (Injectées par LobbyManager au Start())")]
        public static NetworkObject PlayersContainer;

        public static Transform[] SpawnPoints;

        public NetworkVariable<bool> isReady = new(
            false, 
            readPerm: NetworkVariableReadPermission.Everyone,
            writePerm:NetworkVariableWritePermission.Owner);

        public override void OnNetworkSpawn()
        {
            if (IsServer)
            {
                if (SpawnPoints != null && SpawnPoints.Length > 0)
                {
                    int idx = (int)(OwnerClientId % (ulong)SpawnPoints.Length);
                    Transform t = SpawnPoints[idx];
                    transform.SetPositionAndRotation(t.position, t.rotation);
                }
            }

            if (!IsOwner)
                return;
            
            isReady.Value = false;
        
            //Debug.Log("[Lobby] Vous êtes 'pas prêt' (F5=prêt, F6=pas prêt).");

            if (PlayersContainer)
                NetworkObject.TrySetParent(PlayersContainer, true);

            // Notify LobbyManager
            isReady.OnValueChanged += (_, _) =>
            {
                if (LobbyManager.instance && LobbyManager.instance.IsServer)
                    LobbyManager.instance.CheckAllReadyServer();
            };
        }
        
        public void SetReady(bool ready)
        {
            if (MatchState.instance.gameInProgress.Value)
                return;
            
            if (!IsOwner)
                return;
            
            isReady.Value = ready;
            //Debug.Log($"Change is Ready to : {ready}");
        }
    }
}