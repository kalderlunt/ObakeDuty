using System;
using System.Threading.Tasks;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

namespace ObakeDuty.Network
{
    public class RelayJoinRoomButton : MonoBehaviour
    {
        [Header("UI")] 
        [SerializeField] private TMP_InputField joinCodeInput; // saisis le code reçu du host
        [SerializeField] private TMP_Text status; // optionnel
        [SerializeField] private bool verbose = true;
        
        [SerializeField] private GameObject parentButtonsMenu;
        [SerializeField] private GameObject parentTextPlayerReady;
        
        
        bool isBusy;
        public void OnClickJoinRoom()
        {
            if (isBusy) 
                return;
            
            parentButtonsMenu.SetActive(false);
            parentTextPlayerReady.SetActive(true);
            
            _ = ClickJoin();
        }
        
        private async Task ClickJoin()
        {
            if (isBusy) return;
            isBusy = true;
            
            Debug.Log("[CLIENT] ClickJoin démarré.");
            
            
            try
            {
                string joinCode = (joinCodeInput ? joinCodeInput.text : "").Trim();
                if (string.IsNullOrEmpty(joinCode))
                {
                    parentButtonsMenu.SetActive(true);
                    parentTextPlayerReady.SetActive(false);
                    
                    LogError("JoinCode vide.");
                    SetStatus("JoinCode vide.");
                    return;
                }

                // 1) Init UGS
                if (UnityServices.State != ServicesInitializationState.Initialized)
                    await UnityServices.InitializeAsync();

                // 2) Auth anonyme si besoin
                if (!AuthenticationService.Instance.IsSignedIn)
                    await AuthenticationService.Instance.SignInAnonymouslyAsync();

                // 3) Rejoindre l’allocation Relay
                JoinAllocation join = await RelayService.Instance.JoinAllocationAsync(joinCode);
                if (verbose) 
                    Debug.Log($"[CLIENT] Relay join OK. Region={join.Region}");

                // 4) Configurer UnityTransport (client)
                var transport = NetworkManager.Singleton.NetworkConfig.NetworkTransport as UnityTransport;
                if (transport == null)
                {
                    parentButtonsMenu.SetActive(true);
                    parentTextPlayerReady.SetActive(false);
                    
                    LogError("UnityTransport introuvable sur le NetworkManager.");
                    SetStatus("Transport manquant.");
                    return;
                }

                // Client: ip, port, allocIdBytes, key, connData, hostConnData
                transport.SetRelayServerData(
                    join.RelayServer.IpV4,
                    (ushort)join.RelayServer.Port,
                    join.AllocationIdBytes,
                    join.Key,
                    join.ConnectionData,
                    join.HostConnectionData
                );

                // 5) Démarrer le client
                if (!NetworkManager.Singleton.StartClient())
                {
                    parentButtonsMenu.SetActive(true);
                    parentTextPlayerReady.SetActive(false);
                    
                    LogError("StartClient a échoué.");
                    SetStatus("Connexion échouée.");
                    return;
                }

                SetStatus("Connexion en cours…");
                
                if (verbose)
                    SetStatus("Client démarré, connexion via Relay…");
            }
            catch (RequestFailedException rfe)
            {
                parentButtonsMenu.SetActive(true);
                parentTextPlayerReady.SetActive(false);
                
                LogError($"[CLIENT][UGS] {rfe.ErrorCode} - {rfe.Message}");
                SetStatus($"UGS: {rfe.ErrorCode}");
            }
            catch (Exception ex)
            {
                parentButtonsMenu.SetActive(true);
                parentTextPlayerReady.SetActive(false);
                
                LogError("[CLIENT] " + ex);
                SetStatus("Erreur client.");
            }
            finally
            {
                isBusy = false;
            }
        }

        void SetStatus(string s)
        {
            if (status)
                status.text = s;
            
            Debug.Log($"[CLIENT] {s}");
        }

        void LogError(string m)
        {
            Debug.LogError(m);
            
            if (status) 
                status.text = m;
            
            Debug.LogError($"[CLIENT] {m}");
        }
    }
}