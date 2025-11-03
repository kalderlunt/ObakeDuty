using Unity.Netcode;
using UnityEngine;
using UnityEngine.Assertions;

namespace ServerLink
{
    [RequireComponent(typeof(NetworkObject))]
    public class PlayerAvatar : NetworkBehaviour
    {
        [SerializeField] private Renderer renderer;
        private Material instanceMaterial;
        
        // NetworkVariable to sync (write server only) the color across clients
        private readonly NetworkVariable<Color> playerColor = new(writePerm: NetworkVariableWritePermission.Server);

        private void Awake()
        {
            Assert.IsNotNull(renderer, $" [PlayerAvatar] Pas de Renderer sur l’objet {name} NetId={NetworkObjectId}");
            instanceMaterial = renderer.material;
        }

        public override void OnNetworkSpawn()
        {
            playerColor.OnValueChanged += ChangeColor;
            
            // Ensure initial color is applied immediately on spawn (client & server)
            ApplyColor(playerColor.Value);   
            
            if (IsServer)
            {
                playerColor.Value = ColorAllocator.instance.AssignNewColor(OwnerClientId);
            }
        }

        public override void OnNetworkDespawn()
        {
            if (!IsServer)
                return;
            
            playerColor.OnValueChanged -= ChangeColor;
            
            ColorAllocator.instance.ReleaseColor(OwnerClientId);
        }

        private void ChangeColor(Color oldColor, Color newColor)
        {
            //Debug.Log($"OnColorChanged for {gameObject.name}: {oldColor} -> {newColor}");
            ApplyColor(newColor);
        }
        
        private void ApplyColor(Color newColor)
        {
            if (!instanceMaterial)
                return;
            
            instanceMaterial.color = newColor;
        }
    }
}