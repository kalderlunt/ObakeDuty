using System.Threading.Tasks;
using ObakeDuty.Network.Relay;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

namespace Network.Server
{
    public class ServerBootstrapRelay : MonoBehaviour
    {
        [SerializeField] private int maxPlayers = 8;
        [SerializeField] private float idleMinutes = 3f;

        private async void Start()
        {
#if UNITY_SERVER
            await InitServicesAsync();
            Allocation alloc = await RelayService.Instance.CreateAllocationAsync(maxPlayers - 1);
            string code = await RelayService.Instance.GetJoinCodeAsync(alloc.AllocationId);

            var utp = NetworkManager.Singleton.GetComponent<UnityTransport>();
            //utp.SetRelayServerData(new RelayServerData(alloc, "dtls"));
            RelayUtils.ConfigureTransportServer(utp, alloc);

            //Debug.Log($"[RELAY] JOIN_CODE={code}");

            if (!NetworkManager.Singleton.StartServer())
                Debug.LogError("[RELAY] StartServer failed");

            gameObject.AddComponent<RoomAutoShutdown>().Init(idleMinutes);
#endif
        }
        
#if UNITY_SERVER
        private static async Task InitServicesAsync()
        {
            await UnityServices.InitializeAsync();

            if (!AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
#endif
    }
}