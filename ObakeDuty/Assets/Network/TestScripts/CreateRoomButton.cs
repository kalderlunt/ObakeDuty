using System.Text;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.Networking;

namespace ObakeDuty.Network
{
    public class CreateRoomButton : MonoBehaviour
    {
        [Header("RoomManager API")]
    [SerializeField] private string apiBase = "http://kalderlunt.ddns.net:58070"; // adapte si besoin

    public void OnClickCreateRoom()
    {
        _ = CreateRoomAndJoinAsync();
    }

    private async Task CreateRoomAndJoinAsync()
    {
        try
        {
            // 1) Appel API RoomManager (POST /rooms)
            var resp = await PostCreateRoomAsync($"{apiBase}/rooms", "{}");
            if (resp == null || !resp.ok || string.IsNullOrWhiteSpace(resp.joinCode))
            {
                Debug.LogError($"[CLIENT] Room creation failed. Response={JsonUtility.ToJson(resp)}");
                return;
            }

            string joinCode = resp.joinCode.Trim();
            Debug.Log($"[CLIENT] JoinCode reçu: {joinCode}");

            // 2) Init UGS + Auth anonyme
            if (UnityServices.State != ServicesInitializationState.Initialized)
            {
                await UnityServices.InitializeAsync();
            }
            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
                Debug.Log($"[CLIENT] Signed in. PlayerId={AuthenticationService.Instance.PlayerId}");
            }

            // 3) Joindre l'allocation Relay
            JoinAllocation join = await RelayService.Instance.JoinAllocationAsync(joinCode);
            Debug.Log($"[CLIENT] Relay OK. Region={join.Region}");

            // 4) Configurer UnityTransport (Unity 6 / UTP 3.x)
            var transport = (UnityTransport)NetworkManager.Singleton.NetworkConfig.NetworkTransport;

            // Nouvelle API: UseRelayServerData(ip, port, allocIdBytes, connData, hostConnData, key, useDtls)
            transport.SetRelayServerData(
                join.RelayServer.IpV4,
                (ushort)join.RelayServer.Port,
                join.AllocationIdBytes,
                join.ConnectionData,
                join.HostConnectionData,
                join.Key,
                true // DTLS (UDP chiffré). Si besoin de fallback réseau strict, passe à false (UDP clair).
            );

            // 5) Démarrer le client Netcode
            Debug.Log("[CLIENT] Démarrage client Netcode…");
            if (!NetworkManager.Singleton.StartClient())
            {
                Debug.LogError("[CLIENT] StartClient a échoué.");
                return;
            }

            Debug.Log("[CLIENT] Client lancé, connexion via Relay en cours !");
            
            // lance le jeu (gymroom) après avoir appuyer sur le bouton
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[CLIENT] Exception: {ex}");
        }
    }

    // --- Helpers -------------------------------------------------------------

    private async Task<CreateRoomResponse> PostCreateRoomAsync(string url, string jsonBody)
    {
        using var req = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);
        req.uploadHandler = new UploadHandlerRaw(bodyRaw);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

        var op = req.SendWebRequest();
        while (!op.isDone) await Task.Yield();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"[CLIENT] HTTP error: {req.error} | {req.downloadHandler.text}");
            return null;
        }

        var txt = req.downloadHandler.text;
        // Debug.Log($"[CLIENT] /rooms => {txt}");
        return JsonUtility.FromJson<CreateRoomResponse>(txt);
    }
    }
}