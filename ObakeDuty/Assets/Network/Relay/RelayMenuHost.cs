using System.Threading.Tasks;
using ObakeDuty.Network.Relay;
using TMPro;
using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;

namespace ObakeDuty.Network.Shared
{
    
    public class RelayMenuHost : MonoBehaviour
    {
        [SerializeField] private TMP_Text joinCodeDisplay;
        [SerializeField] private string gymRoomSceneName = "GymRoom";
        [SerializeField] private int maxPlayers = 8;

        private async Task EnsureServices()
        {
            if (UnityServices.State == ServicesInitializationState.Uninitialized)
                await UnityServices.InitializeAsync();
            
            if (!AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
        
        public async void OnClickHost()
        {
            try
            {
                await EnsureServices();

                Allocation allocation = await RelayService.Instance.CreateAllocationAsync(maxPlayers - 1);
                string codeToJoin = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

                UnityTransport utp = NetworkManager.Singleton.GetComponent<UnityTransport>();
                RelayUtils.ConfigureTransportServer(utp, allocation); // Using "dtls" for secure connection - dtls is an acronym for Datagram Transport Layer Security.

                if (!NetworkManager.Singleton.StartHost())
                {
                    Debug.LogError("[RELAY] Failed to start host.");
                    return;
                }

                if (joinCodeDisplay)
                    joinCodeDisplay.text = $"Code to join: {codeToJoin}";

                NetworkManager.Singleton.SceneManager.LoadScene(gymRoomSceneName,
                    UnityEngine.SceneManagement.LoadSceneMode.Single);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[RELAY] Exception during host setup: {e.Message}");
            }
        }
    }
}