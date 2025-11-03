using ObakeDuty.Network.Relay;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

namespace Network.Relay
{
    public class HeadlessBootstrap : MonoBehaviour
    {
        async void Start()
        {
#if UNITY_SERVER
            // init UGS (Authentication/Relay) avant, si ce n’est pas déjà fait...
            // await UnityServices.InitializeAsync();
            // await AuthenticationService.Instance.SignInAnonymouslyAsync();

            if (UnityServices.State != ServicesInitializationState.Initialized)
                await UnityServices.InitializeAsync();

            if (!AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            
            // 1) Allocation côté host
            const int maxPlayers = 8;
            Allocation alloc = await RelayService.Instance.CreateAllocationAsync(maxPlayers);

            // 2) Récupérer le join code
            string joinCode = await RelayService.Instance.GetJoinCodeAsync(alloc.AllocationId);

            // 3) Brancher l’UTP sur Relay (Unity Transport)
            var utp = (UnityTransport)NetworkManager.Singleton.NetworkConfig.NetworkTransport;
            
            RelayUtils.ConfigureTransportServer(utp, alloc);

            // 4) Lancer l’host
            NetworkManager.Singleton.StartHost();

            // 5) LOG CRITIQUE POUR LE ROOMMANAGER
            Debug.Log($"JOIN_CODE={joinCode}");
            // (ne change pas la casse ni le format, le RoomManager le cherche tel quel)
#endif
        }
    }
}