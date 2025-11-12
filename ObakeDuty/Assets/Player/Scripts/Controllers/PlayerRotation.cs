using Unity.Netcode;
using UnityEngine;
using UnityEngine.Assertions;

namespace Player
{
    public class PlayerRotation : PlayerController
    {
        [SerializeField] private Camera cam;
        
        [Header("Look")]
        [SerializeField] private float sensX = 1.5f;
        [SerializeField] private float sensY = 1.2f;
        [SerializeField] private float minPitch = -80f;
        [SerializeField] private float maxPitch =  80f;
        
        void Start()
        {
            Assert.IsNotNull(cam, $"[FpsCameraController] Pas de Camera sur l’objet {cam.name}");
        }
        
        // ------------------------------------
        // ----------- SERVER LOGIC -----------
        // ------------------------------------
        
        
        private void RotateTransform(Vector2 lookInput)
        {
            // rotation joueur
            transform.Rotate(Vector3.up * lookInput.x * sensX);
            
            //Debug.Log($"[LOOK][CLT {OwnerClientId}] lookInput=({lookInput.x:0.00},{lookInput.y:0.00})");
            //Debug.Log($"[LOOK][CLT {OwnerClientId}] playerRot=({transform.localEulerAngles.x:0.00},{transform.localEulerAngles.y:0.00},{transform.localEulerAngles.z:0.00})");
        }
        
        
        
        [Rpc(SendTo.ClientsAndHost)]
        private void RotateCameraRpc(Vector2 lookInput)
        {
            // rotation caméra
            float pitch = cam.transform.localEulerAngles.x;
            
            if (pitch > 180f)
                pitch -= 360f; // convert to [-180,180]
            
            pitch -= lookInput.y * sensY;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            
            cam.transform.localEulerAngles = new Vector3(pitch, 0f, 0f);
        }
        
        
        // --------------------------------------------
        // ----------- RPCs (Call by owner) -----------
        // --------------------------------------------
        
        public void Rotate(Vector2 lookInput)
        {
            RotateTransform(lookInput);
            RotateCameraSendToServerRpc(lookInput);
        }
        
        [Rpc(SendTo.Server)]
        public void RotateCameraSendToServerRpc(Vector2 lookInput)
        {
            RotateCameraRpc(lookInput);
        }
    }
}