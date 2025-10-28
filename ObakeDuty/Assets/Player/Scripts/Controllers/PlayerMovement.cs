using Unity.Netcode;
using UnityEngine;
using UnityEngine.Assertions;

namespace Player
{
    public class PlayerMovement : PlayerController
    {
        [SerializeField] private MovementConfig config;
        [SerializeField] private CapsuleCollider transformCollider;
        [SerializeField] float distToGround = 0.1f;
        
        
        private Rigidbody rb;
        private bool isSprinting = false; 
        private bool isMoving = false;
        private Vector2 currentMoveInput = Vector2.zero;
        
        
        public void Start()
        {
            Assert.IsNotNull(rb, $"[PlayerMovement] Pas de Rigidbody sur l’objet {name} NetId={NetworkObjectId}");
        }
        
        public void SetRigibody(Rigidbody rigidbody)
        {
            rb = rigidbody;
        }
        
        private void Update()
        {
            if (!IsServer)
                return;
            
            ApplyMovement();
        }
        
        
        // ---------------------------------------------
        // ----------- SERVER LOGIC & Client -----------
        // ---------------------------------------------
        
        private void ApplyMovement()
        {
            // direction 2D -> espace monde (X,Z)
            Vector3 inputDir = (transform.right * currentMoveInput.x + transform.forward * currentMoveInput.y);
            
            float speed = isSprinting ? config.moveSpeed * config.multiplierSprint : config.moveSpeed;

            Vector3 horiz = inputDir.sqrMagnitude > 0.001f ? inputDir.normalized * (speed * 100 * Time.deltaTime) : Vector3.zero;
            
            Vector3 v = rb.linearVelocity;
            v.x = horiz.x;
            v.z = horiz.z;
            rb.linearVelocity = v;

            if (horiz.sqrMagnitude > 0.0001f)
                Debug.Log($"[MOVE][SRV {OwnerClientId}] vel=({v.x:0.00},{v.y:0.00},{v.z:0.00}) input={currentMoveInput}");
        }
        
        private bool IsGrounded()
        {
            return Physics.Raycast(transform.position, Vector3.down, transformCollider.height * 0.5f + distToGround, ~0, QueryTriggerInteraction.Ignore);
        }
        
        private void ApplyJump()
        {
            if (IsGrounded())
            {
                Vector3 v = rb.linearVelocity;
                v.y = config.jumpForce; // impulse simple
                rb.linearVelocity = v;
                Debug.Log("[JUMP] impulse");
            }
        }
        
        private void OnDrawGizmos()
        {
            // ground check
            Gizmos.color = Color.green;
            
            Gizmos.DrawRay(transform.position, Vector3.down * (transformCollider.height * 0.5f + distToGround));
        }
        
        // --------------------------------------------
        // ----------- RPCs (Call by owner) -----------
        // --------------------------------------------
        
        public void Move(Vector2 moveInput, bool isMovingInput)
        {
            currentMoveInput = moveInput;
            isMoving = isMovingInput;
            Debug.Log($"Input Move=({moveInput.x:0.00},{moveInput.y:0.00}), isMoving={isMovingInput}");

            ApplyMovement();
        }
        
        public void Jump()
        {
            ApplyJump();
        }
        
        public void SetSprinting(bool sprinting)
        {
            isSprinting = sprinting;
        }
    }
}