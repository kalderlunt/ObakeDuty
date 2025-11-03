using UnityEngine;

public class DoorRelay : MonoBehaviour
{
    [SerializeField] private PlayerClickDoor playerClickDoor;

    public PlayerClickDoor GetPlayerClickDoor()
    {
        return playerClickDoor;
    }
}
