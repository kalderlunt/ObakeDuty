using System;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.Networking;

namespace ObakeDuty.Network
{
    [DisallowMultipleComponent]
    public class RelayCreateRoomButton : MonoBehaviour
    {
        [Header("RoomManager API")]
        [Tooltip("Base URL du RoomManager (HTTPS). Ex: https://kalderlunt.ddns.net:58070")]
        [SerializeField] private string apiBase = "https://kalderlunt.ddns.net:58070";

        [Header("Unity Gaming Services")]
        [Tooltip("Nom d'environnement UGS (ex: production, development). Laisse vide pour prendre UGS_ENV_ID (env var) ou 'production'.")]
        [SerializeField] private string ugsEnvironmentOverride = "";

        [Header("UI")]
        [Tooltip("Si présent, le JoinCode sera affiché ici.")]
        [SerializeField] private TMP_Text joinCodeText;
        
        
        [SerializeField] private GameObject parentButtonsMenu;
        [SerializeField] private GameObject parentTextPlayerReady;
        
        
        [Header("Options")]
        [Tooltip("Active des logs détaillés dans la console.")]
        [SerializeField] private bool verboseLogs = true;
        
        //[Tooltip("Active/force DTLS (UDP chiffré). Si false: UDP clair.")]
        //[SerializeField] private bool useDtls = true;

        bool isBusy;

        private void Awake()
        {
            parentButtonsMenu.SetActive(true);
            parentTextPlayerReady.SetActive(false);
        }

        // Bouton UI → OnClick
        public void OnClickCreateRoom()
        {
            if (isBusy) 
                return;
            
            
            parentButtonsMenu.SetActive(false);
            parentTextPlayerReady.SetActive(true);
            
            _ = ClickCreateHost();
        }

        private async Task ClickCreateHost()
        {
            if (isBusy) return;
            isBusy = true;

            try
            {
                // 1) Init UGS (environnement par défaut de ton projet)
                if (UnityServices.State != ServicesInitializationState.Initialized)
                    await UnityServices.InitializeAsync();

                // 2) Auth anonyme si besoin
                if (!AuthenticationService.Instance.IsSignedIn)
                    await AuthenticationService.Instance.SignInAnonymouslyAsync();

                // 3) Créer une allocation Relay (10 clients max)
                Allocation alloc = await RelayService.Instance.CreateAllocationAsync(maxConnections: 4);
                string joinCode = await RelayService.Instance.GetJoinCodeAsync(alloc.AllocationId);
                
                if (isBusy)
                    Debug.Log("[HOST] JoinCode = " + joinCode);
                
                if (joinCodeText)
                    joinCodeText.text = "Join: " + joinCode;

                // 4) Configurer UnityTransport avec l’allocation
                var transport = NetworkManager.Singleton.NetworkConfig.NetworkTransport as UnityTransport;
                if (transport == null)
                {
                    Debug.LogError("[HOST] UnityTransport introuvable sur le NetworkManager.");
                    return;
                }

                // API UTP: ip, port, allocationIdBytes, key, connectionData
                transport.SetRelayServerData(
                    alloc.RelayServer.IpV4,
                    (ushort)alloc.RelayServer.Port,
                    alloc.AllocationIdBytes,
                    alloc.Key,
                    alloc.ConnectionData
                );

                // 5) Démarrer l’hôte → Netcode spawnera ton PlayerPrefab automatiquement
                if (!NetworkManager.Singleton.StartHost())
                {
                    Debug.LogError("[HOST] StartHost a échoué.");
                    
                    parentButtonsMenu.SetActive(true);
                    parentTextPlayerReady.SetActive(false);
                    
                    return;
                }
                
                if (verboseLogs) 
                    Debug.Log("[HOST] Host démarré. Le joueur local est spawné.");
            }
            catch (RequestFailedException rfe)
            {
                Debug.LogError($"[HOST][UGS] {rfe.ErrorCode} - {rfe.Message}");
                
                parentButtonsMenu.SetActive(true);
                parentTextPlayerReady.SetActive(false);
            }
            catch (Exception ex)
            {
                Debug.LogError("[HOST] " + ex);
                
                parentButtonsMenu.SetActive(true);
                parentTextPlayerReady.SetActive(false);
            }
            finally
            {
                isBusy = false;
            }
        }
    }
}
