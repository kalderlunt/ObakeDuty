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
        
        private void Update()
        {
            
        }
        
        public void ApplyInput(Vector2 lookInput)
        {
            //float mouseX = lookInput.x * sensX;
            //float mouseY = lookInput.y * sensY;
        }
    }
}