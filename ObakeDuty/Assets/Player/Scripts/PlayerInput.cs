using Unity.Netcode;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.InputSystem;

namespace Player
{
    [RequireComponent(typeof(PlayerMovement))]
    [RequireComponent(typeof(PlayerRotation))]
    public class PlayerInput : NetworkBehaviour
    {
        private Vector2 direction = Vector2.zero;
        
        private Rigidbody rb;
        
        private PlayerMovement playerMovement;
        private PlayerRotation playerRotation;
        
        
        private void Awake()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            
            rb = GetComponent<Rigidbody>();
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            
            playerMovement = GetComponent<PlayerMovement>();
            playerMovement.SetRigibody(rb);
            
            playerRotation = GetComponent<PlayerRotation>();
            
            
            Assert.IsNotNull(rb, $"[PlayerInput] Pas de Rigidbody sur l’objet {name} NetId={NetworkObjectId}");
            Assert.IsNotNull(playerMovement, $"[PlayerInput] Pas de PlayerMovement sur l’objet {name} NetId={NetworkObjectId}");
            Assert.IsNotNull(playerRotation, $"[PlayerInput] Pas de PlayerRotation sur l’objet {name} NetId={NetworkObjectId}");
        }
        
        public override void OnNetworkSpawn()
        {
            Debug.Log($"[PlayerInput] OnNetworkSpawn IsOwner={IsOwner} IsClient={IsClient} IsServer={IsServer} OwnerClientId={OwnerClientId} LocalClientId={NetworkManager.LocalClientId}");
            
            if (IsOwner)
            {
                rb.isKinematic = false;
                Debug.Log($"[INPUT] Actif (Owner). Obj={name} NetId={NetworkObjectId}");
            }
            else
            {
                Debug.Log($"[INPUT] Désactivé (non-owner). Obj={name} NetId={NetworkObjectId}");
            }
        }
        
        
        public void OnMove(InputAction.CallbackContext ctx)
        {
            if (!IsOwner)
                return;
            
            direction = ctx.ReadValue<Vector2>();
            playerMovement.Move(direction, true);
            
            if (ctx.canceled)
                playerMovement.Move(direction, false);
        }

        public void OnRotate(InputAction.CallbackContext ctx)
        {
            if (!IsOwner)
                return;
            
            Vector2 rotateInput = ctx.ReadValue<Vector2>();
            playerRotation.Rotate(rotateInput);
        }

        public void OnJump(InputAction.CallbackContext ctx)
        {
            if (!IsOwner)
                return;

            if (ctx.performed)
            {
                playerMovement.Jump();
            }
        }
        
        public void OnSprint(InputAction.CallbackContext ctx)
        {
            if (!IsOwner)
                return;
            
            if (ctx.started)
            {
                playerMovement.SetSprinting(true);
            }
            else if (ctx.canceled)
            {
                playerMovement.SetSprinting(false);
            }
        }
    }
}