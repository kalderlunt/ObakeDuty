using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

public class DoorScript : NetworkBehaviour
{
    [SerializeField] private BoxCollider triggerZone;
    [SerializeField] private NetworkAnimator animator;
    private List<PlayerClickDoor> players = new();
    public bool isActive = true;

    public void Start()
    {
        Debug.Log("Door Start");
        triggerZone.GetComponent<TriggerRelay>().onTriggerEnter += OnTriggerEnter;
        triggerZone.GetComponent<TriggerRelay>().onTriggerExit += OnTriggerExit;
    }

    public void OnTriggerEnter(Collider other)
    {
        Debug.Log("Door OnTriggerEnter");
        DoorRelay relay = other.GetComponent<DoorRelay>();

        if (relay == null) return;
        
        PlayerClickDoor player = relay.GetPlayerClickDoor();
        
        if (player != null && !players.Contains(player))
        {
            players.Add(player);
            player.onDoorClicked += OnDoorClicked;
            player.DoorZoneEnter();
        }
    }
    
    public void OnTriggerExit(Collider other)
    {
        Debug.Log("Door OnTriggerExit");
        DoorRelay relay = other.GetComponent<DoorRelay>();

        if (relay == null) return;
        
        PlayerClickDoor player = relay.GetPlayerClickDoor();
        
        if (player != null && players.Contains(player))
        {
            players.Remove(player);
            player.onDoorClicked -= OnDoorClicked;
            player.DoorZoneExit();
        }
    }

    private void OnDoorClicked(PlayerClickDoor player)
    {
        if (!isActive) return;
        animator.Animator.SetBool("Open", !animator.Animator.GetBool("Open"));
    }
}
