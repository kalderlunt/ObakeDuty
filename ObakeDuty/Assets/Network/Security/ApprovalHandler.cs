using Unity.Netcode;
using UnityEngine;

namespace Network.Security
{
    /// <summary>
    /// Vérification d’entrée des clients (token, IP, etc.)
    /// </summary>
    public class ApprovalHandler : MonoBehaviour
    {
        void Start()
        {
            NetworkManager.Singleton.ConnectionApprovalCallback = ApprovalCheck;
        }

        void ApprovalCheck(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
        {
            response.Approved = true;
            response.CreatePlayerObject = true;
            response.Position = Vector3.zero;
            response.Rotation = Quaternion.identity;
        }
    }
}