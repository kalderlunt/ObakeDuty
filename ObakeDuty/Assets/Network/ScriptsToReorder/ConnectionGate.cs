using System;
using Unity.Netcode;
using UnityEngine;

namespace ObakeDuty.Network
{
    public class ConnectionGate :  MonoBehaviour
    {
        private void OnEnable()
        {
            if (NetworkManager.Singleton)
                NetworkManager.Singleton.ConnectionApprovalCallback += ApprovalCheck;
        }

        private void OnDisable()
        {
            if (NetworkManager.Singleton)
                NetworkManager.Singleton.ConnectionApprovalCallback -= ApprovalCheck;
        }

        private void ApprovalCheck(NetworkManager.ConnectionApprovalRequest req,
            NetworkManager.ConnectionApprovalResponse res)
        {
            bool allow = !(MatchState.instance && MatchState.instance.gameInProgress.Value);
            res.Approved = allow;
            res.CreatePlayerObject = true;
            res.Pending = false;
        }
    }
}