using Unity.Netcode;
using UnityEngine;
using UnityEngine.Assertions;

namespace Player
{
    public class OwnerCameraEnabler : NetworkBehaviour
    {
        [SerializeField] private Camera cam;
        [SerializeField] private AudioListener audioListener;

        public override void OnNetworkSpawn()
        {
            Assert.IsNotNull(cam, $"[OwnerCameraEnabler] Pas de Camera sur l’objet {name} NetId={NetworkObjectId}");
            Assert.IsNotNull(audioListener, $"[OwnerCameraEnabler] Pas d’AudioListener sur l’objet {name} NetId={NetworkObjectId}");
            
            bool enable = IsOwner;
            
            cam.enabled = enable;
            audioListener.enabled = enable;
        }
    }
}