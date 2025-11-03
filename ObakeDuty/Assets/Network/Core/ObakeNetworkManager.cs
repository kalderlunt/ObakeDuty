using Unity.Netcode;
using UnityEngine;
using UnityEngine.Assertions;

namespace ObakeDuty.Network.Core
{
    /// <summary>
    /// Wrapper global NetworkManager (singleton available everywhere).
    /// </summary>
    [DefaultExecutionOrder(-500)]
    public class ObakeNetworkManager : MonoBehaviour
    {
        public static ObakeNetworkManager instance { get; private set; }
        public NetworkManager networkManager => NetworkManager.Singleton;

        private void Awake()
        {
            if (instance && instance != this)
            {
                Destroy(this.gameObject);
                return;
            }
            
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }

        private void Start()
        {
            Assert.IsNotNull(networkManager, $"[NETWORK] No NetworkManager found in the scene.");
        }
    }
}