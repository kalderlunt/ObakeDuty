using UnityEngine;

namespace Player
{
    [CreateAssetMenu(fileName = "MovementConfig", menuName = "Player/Movement Config")]
    public class MovementConfig : ScriptableObject
    {
        public float moveSpeed = 5f;
        public float multiplierSprint = 2f;
        public float mass = 60;
        public float jumpForce = 6f;
    }
}