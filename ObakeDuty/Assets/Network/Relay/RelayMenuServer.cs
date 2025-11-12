using System.Threading.Tasks;
using ObakeDuty.Network.Relay;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

namespace Network.Relay
{
    public class RelayMenuServer : MonoBehaviour
    {
        [SerializeField] TMPro.TMP_Text joinCodeDisplay;
        [SerializeField] string roomManagerHost = "51.xx.xx.xx";
        [SerializeField] int roomManagerPort = 58070;

        async Task EnsureServices()
        {
            if (UnityServices.State == ServicesInitializationState.Uninitialized)
                await UnityServices.InitializeAsync();
            if (!AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }

        public async void OnClickCreateServer()
        {
            try
            {
                await EnsureServices();

                var res = await RoomApiClient.CreateOnServerAsync(roomManagerHost, roomManagerPort);
                if (!res.ok)
                {
                    Debug.LogError($"RoomManager error: {res.err}"); return;
                }

                if (joinCodeDisplay)
                    joinCodeDisplay.text = $"Code: {res.code}";

                JoinAllocation join = await RelayService.Instance.JoinAllocationAsync(res.code);
                UnityTransport utp = NetworkManager.Singleton.GetComponent<UnityTransport>();
                
                RelayUtils.ConfigureTransportClient(utp, join);
                NetworkManager.Singleton.StartClient();
            }
            catch (System.Exception e)
            {
                Debug.LogError(e);
            }
        }
    }
}