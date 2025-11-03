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
        private PlayerPickArtefact playerPickArtefact;
        private PlayerClickDoor playerClickDoor;
        private UnityEngine.InputSystem.PlayerInput playerInput;
        
        
        private void Awake()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            
            rb = GetComponent<Rigidbody>();
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            
            playerMovement = GetComponent<PlayerMovement>();
            
            playerRotation = GetComponent<PlayerRotation>();
            
            playerPickArtefact = GetComponent<PlayerPickArtefact>();
            
            playerClickDoor = GetComponent<PlayerClickDoor>();
            
            playerInput = GetComponent<UnityEngine.InputSystem.PlayerInput>();
            
            
            Assert.IsNotNull(rb, $"[PlayerInput] Pas de Rigidbody sur l’objet {name} NetId={NetworkObjectId}");
            Assert.IsNotNull(playerMovement, $"[PlayerInput] Pas de PlayerMovement sur l’objet {name} NetId={NetworkObjectId}");
            Assert.IsNotNull(playerRotation, $"[PlayerInput] Pas de PlayerRotation sur l’objet {name} NetId={NetworkObjectId}");
            Assert.IsNotNull(playerPickArtefact, $"[PlayerInput] Pas de PlayerPickArtefact sur l’objet {name} NetId={NetworkObjectId}");
            Assert.IsNotNull(playerClickDoor, $"[PlayerInput] Pas de PlayerClickDoor sur l’objet {name} NetId={NetworkObjectId}");
            
            Assert.IsNotNull(playerInput, $"[PlayerInput] Pas de PlayerInput sur l’objet {name} NetId={NetworkObjectId}");
            
            playerMovement.SetRigibody(rb);
            
            playerInput.neverAutoSwitchControlSchemes = true;
            playerInput.DeactivateInput();
            playerInput.enabled = false;
        }
        
        public override void OnNetworkSpawn()
        {
            Debug.Log($"[PlayerInput] OnNetworkSpawn IsOwner={IsOwner} IsClient={IsClient} IsServer={IsServer} OwnerClientId={OwnerClientId} LocalClientId={NetworkManager.LocalClientId}");
            
            if (IsOwner)
            {
                rb.isKinematic = false;
                Debug.Log($"[INPUT] Actif (Owner). Obj={name} NetId={NetworkObjectId}");
                
                if (playerInput != null)
                {
                    playerInput.enabled = true;
                    playerInput.ActivateInput();
                    /*if (playerInput.currentActionMap == null && playerInput.actions != null)
                        playerInput.SwitchCurrentActionMap("Gameplay");*/
                }
                enabled = true;
            }
            else
            {
                Debug.Log($"[INPUT] Désactivé (non-owner). Obj={name} NetId={NetworkObjectId}");
                if (playerInput != null)
                {
                    try
                    {
                        playerInput.user.UnpairDevices();
                    } catch {}
                    
                    playerInput.DeactivateInput();
                    playerInput.enabled = false;
                }
                enabled = false;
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
        
        public void OnTryPickup(InputAction.CallbackContext ctx)
        {
            if (!IsOwner)
                return;
            
            if (ctx.started)
            {
                playerPickArtefact.TryPickup(true);
            }
            else if (ctx.canceled)
            {
                playerPickArtefact.TryPickup(false);
            }
        }

        public void OnTryClickDoor(InputAction.CallbackContext ctx)
        {
            if (!IsOwner) return;

            if (ctx.started)
            {
                playerClickDoor.TryClick(true);
            }
            else if (ctx.canceled)
            {
                playerClickDoor.TryClick(false);
            }
        }
    }
}