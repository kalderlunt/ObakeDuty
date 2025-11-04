using System;
using Unity.Netcode;
using UnityEngine;

public class PlayerClickDoor : NetworkBehaviour
{
    public Action onDoorClicked;
    private bool canClickDoor = false;
    
    public void DoorZoneEnter()
    {
        if (!IsOwner) return;
        
        //Debug.Log("[PlayerClickDoor] DoorZoneEnter");
        
        canClickDoor = true;
    }

    public void DoorZoneExit()
    {
        if (!IsOwner) return;
        
        //Debug.Log("[PlayerClickDoor] DoorZoneExit");
        canClickDoor = false;
    }
    
    public void TryClick()
    {
        //Debug.Log("[PlayerClickDoor] TryClick");

        if (!canClickDoor) return;
        
        onDoorClicked?.Invoke();
    }
}
