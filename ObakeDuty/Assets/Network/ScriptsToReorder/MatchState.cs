using System;
using Unity.Netcode;

namespace ObakeDuty.Network
{
    public class MatchState : NetworkBehaviour
    {
        public static MatchState instance { get; private set; }

        public NetworkVariable<bool> gameInProgress = new(
            false,
            readPerm:NetworkVariableReadPermission.Everyone,
            writePerm:NetworkVariableWritePermission.Owner);

        private void Awake()
        {
            if (instance && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
}