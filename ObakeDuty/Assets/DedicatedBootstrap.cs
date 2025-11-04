using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using System;
using ObakeDuty.Network.Relay;
using Unity.Services.Core.Environments;

public class DedicatedBootstrap : MonoBehaviour
{
    [Serializable] class CreateRoomResponse { public bool ok; public string joinCode; public string roomId; }
    
    
    private async void Start()
    { 
        Application.targetFrameRate = 60;
        //Debug.Log("[BOOT] Starting ObakeDuty dedicated server (Unity 6)");

        try
        {
            // === Variables d'env fournies par RoomManager ===
            string projectId   = Environment.GetEnvironmentVariable("UGS_PROJECT_ID");
            string envName     = Environment.GetEnvironmentVariable("UGS_ENV_ID") ?? "production";
            string roomId      = Environment.GetEnvironmentVariable("OBK_ROOM_ID") ?? Guid.NewGuid().ToString("N");

            // === Init UGS ===
            var init = new InitializationOptions()
                .SetEnvironmentName(envName);   // plus de SetProjectId en Unity 6

            await UnityServices.InitializeAsync(init);

            await UnityServices.InitializeAsync(init);
            //Debug.Log("[BOOT] Unity Services initialized");

            // === Auth serveur : profil 'server' + anonyme ===
            // (SignInWithServerAsync a changé selon versions → on reste sur l’anonyme avec un profil dédié)
            AuthenticationService.Instance.SwitchProfile("server");
            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            }
            //Debug.Log($"[BOOT] Authenticated as server profile. PlayerId={AuthenticationService.Instance.PlayerId}");

            // === Création allocation Relay (host) ===
            const int maxPlayers = 8;
            Allocation alloc = await RelayService.Instance.CreateAllocationAsync(maxPlayers);
            string joinCode = await RelayService.Instance.GetJoinCodeAsync(alloc.AllocationId);

            // ===== IMPORTANT : afficher pour RoomManager =====
            Debug.Log($"JOIN_CODE:{joinCode}");
            //Debug.Log($"[BOOT] Relay allocation OK (JoinCode={joinCode}, RoomId={roomId})");

            // === Config Transport NGO/UTP ===
            var transport = (UnityTransport)NetworkManager.Singleton.NetworkConfig.NetworkTransport;

            // Certaines versions demandent un RelayServerData explicite, d'autres acceptent directement l'Allocation.
            bool configured = TryConfigureTransport(transport, alloc);
            if (!configured)
            {
                Debug.LogError("[BOOT] Failed to configure UnityTransport with Relay data");
                return;
            }

            // === Démarrage serveur NGO ===
            if (!NetworkManager.Singleton.StartServer())
            {
                Debug.LogError("[BOOT] NetworkManager failed to StartServer()");
                return;
            }

            //Debug.Log("[BOOT] Server started and awaiting clients via Relay…");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[BOOT ERROR] {ex}");
        }
    }
    
    /// <summary>
    /// Gère les variations d’API entre UnityTransport/Relay versions.
    /// </summary>
    private bool TryConfigureTransport(UnityTransport transport, Allocation alloc)
    {
        try
        {
            // Tentative 1 : signature la plus récente (objet RelayServerData explicite)
            // RelayServerData a deux constructeurs selon versions : (Allocation,"dtls") et (JoinAllocation,"dtls")
            //var rsd = new RelayServerData(alloc, "dtls");
            //transport.SetRelayServerData(rsd);
            RelayUtils.ConfigureTransportServer(transport, alloc); // Assure la config complète
            return true;
        }
        catch (MissingMethodException)
        {
            // Tentative 2 : ancienne surcharge (passer l’Allocation directement)
            try
            {
                //transport.SetRelayServerData(alloc, "dtls");
                RelayUtils.ConfigureTransportServer(transport, alloc);
                return true;
            }
            catch (Exception e2)
            {
                Debug.LogError("[BOOT] SetRelayServerData(alloc, \"dtls\") failed: " + e2.Message);
                return false;
            }
        }
        catch (Exception e)
        {
            Debug.LogError("[BOOT] SetRelayServerData(new RelayServerData(...)) failed: " + e.Message);
            return false;
        }
    }
    
    public async void OnClickCreateRoom()
    {
        var url = "http://kalderlunt.ddns.net:58070/rooms";
        using var req = UnityEngine.Networking.UnityWebRequest.PostWwwForm(url, "");
        await req.SendWebRequest();
        //Debug.Log(req.downloadHandler.text);
    }
}
