using Unity.Netcode;
using UnityEngine;
using UnityEngine.Assertions;

namespace Player
{
    public class PlayerMovement : PlayerController
    {
        [SerializeField] private MovementConfig config;

        private Rigidbody rb;
        private bool isSprinting = false; 
        private Vector2 currentMoveInput = Vector2.zero;
        
        
        
        public void Start()
        {
            Assert.IsNotNull(rb, $"[PlayerMovement] Pas de Rigidbody sur l’objet {name} NetId={NetworkObjectId}");
        }
        
        public void SetRigibody(Rigidbody rigidbody)
        {
            rb = rigidbody;
        }
        
        private void FixedUpdate()
        {
            if (!IsServer)
                return;
            
            ApplyMovementServer();
        }
        
        
        // ---------------------------------------------
        // ----------- SERVER LOGIC & Client -----------
        // ---------------------------------------------
        
        private void ApplyMovementServer()
        {
            // direction 2D -> espace monde (X,Z)
            Vector3 inputDir = (transform.right * currentMoveInput.x + transform.forward * currentMoveInput.y);
            float speed = isSprinting ? config.moveSpeed * config.multiplierSprint : config.moveSpeed;

            Vector3 horiz = inputDir.sqrMagnitude > 0.001f ? inputDir.normalized * speed : Vector3.zero;

            // conserve la vitesse verticale actuelle (gravité gérée par Rigidbody si Use Gravity = ON)
            Vector3 v = rb.linearVelocity;
            v.x = horiz.x;
            v.z = horiz.z;
            rb.linearVelocity = v;

            if (horiz.sqrMagnitude > 0.0001f)
                Debug.Log($"[MOVE][SRV {OwnerClientId}] vel=({v.x:0.00},{v.y:0.00},{v.z:0.00}) input={currentMoveInput}");
        }
        
        private bool IsGrounded()
        {
            const float radius = 0.25f;
            const float dist = 0.1f;
            return Physics.SphereCast(transform.position + Vector3.up * 0.2f, radius, Vector3.down,
                out _, 0.2f + dist, ~0, QueryTriggerInteraction.Ignore);
        }
        
        private void ApplyJumpServer()
        {
            if (IsGrounded())
            {
                Vector3 v = rb.linearVelocity;
                v.y = config.jumpForce; // impulse simple
                rb.linearVelocity = v;
                Debug.Log("[JUMP] impulse");
            }
        }
        
        private void OnDrawGizmosSelected()
        {
            // ground check
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.2f, 0.25f);
        }
        
        // --------------------------------------------
        // ----------- RPCs (Call by owner) -----------
        // --------------------------------------------
        
        [ServerRpc]
        public void MoveServerRpc(Vector2 moveInput)
        {
            currentMoveInput = moveInput;
        }
        
        [ServerRpc]
        public void JumpServerRpc()
        {
            ApplyJumpServer();
        }

        
        [ServerRpc]
        public void SetSprintingServerRpc(bool sprinting)
        {
            isSprinting = sprinting;
        }
    }
}