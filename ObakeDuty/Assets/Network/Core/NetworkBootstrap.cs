using UnityEngine;
using UnityEngine.SceneManagement;

namespace ObakeDuty.Network.Core
{
    /// <summary>
    /// Bootstrap : Detects headless servers; otherwise, does nothing.
    /// </summary>
    public class NetworkBootstrap : MonoBehaviour
    {
        [SerializeField] private string defaultScene = "Menu";
        
        private void Awake()
        {
#if UNITY_SERVER
            //Debug.Log("[BOOTSTRAP] Starting in SERVER mode.");
            SceneManager.LoadScene(defaultScene);
#else
            //Debug.Log("[BOOSTRAP] Starting in CLIENT/EDITOR mode.");
#endif
        }
    }
}