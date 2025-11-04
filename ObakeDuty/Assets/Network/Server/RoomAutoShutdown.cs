using Unity.Netcode;
using UnityEngine;

namespace Network.Server
{
    public class RoomAutoShutdown : MonoBehaviour
    {
        private float lastActive;
        private float idleLimit;

        public void Init(float minutes)
        {
            idleLimit = minutes * 60f;
            lastActive = Time.realtimeSinceStartup;
            
            NetworkManager nm = NetworkManager.Singleton;
            
            nm.OnClientConnectedCallback += OnEvt;
            nm.OnClientDisconnectCallback += OnEvt;
        }
        
        private void OnDestroy()
        {
            NetworkManager nm = NetworkManager.Singleton;
            
            if (nm == null)
                return;
            
            nm.OnClientConnectedCallback -= OnEvt;
            nm.OnClientDisconnectCallback -= OnEvt;
        }
        
        void OnEvt(ulong _) => lastActive = Time.realtimeSinceStartup;

        private void Update()
        {
#if UNITY_SERVER
            int players = NetworkManager.Singleton.ConnectedClientsList.Count;
            if (players <= 0 && Time.realtimeSinceStartup - lastActive > idleLimit)
            {
                //Debug.Log("[ROOM] timeout -> quit");
                Application.Quit();
            }
#endif
        }
    }
}