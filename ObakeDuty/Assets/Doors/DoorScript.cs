using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

public class DoorScript : NetworkBehaviour
{
    [SerializeField] private BoxCollider triggerZone;
    [SerializeField] private NetworkAnimator animator;
    private List<PlayerClickDoor> players = new();

    public NetworkVariable<bool> isActive = new (true, NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner);
    
    public NetworkVariable<bool> isOpen = new (false, NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner);

    public void Start()
    {
        //Debug.Log("Door Start");
        triggerZone.GetComponent<TriggerRelay>().onTriggerEnter += OnTriggerEnter;
        triggerZone.GetComponent<TriggerRelay>().onTriggerExit += OnTriggerExit;
        isOpen.OnValueChanged += DoAnimation;
    }

    public void OnTriggerEnter(Collider other)
    {
        //Debug.Log("Door OnTriggerEnter");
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
        //Debug.Log("Door OnTriggerExit");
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

    private void OnDoorClicked()
    {
        if (!isActive.Value) return;
        
        OnDoorClickedRpc();
    }

    [Rpc(SendTo.Everyone)]
    private void OnDoorClickedRpc()
    {
        if (!IsOwner) return;
        
        isOpen.Value = !isOpen.Value;
    }

    public void SetIsActive()
    {
        if (!IsOwner) return;
        isActive.Value = true;
    }

    public void ResetIsActive()
    {
        if (!IsOwner) return;
        isActive.Value = false;
    }

    private void DoAnimation(bool _, bool _2)
    {
        animator.Animator.SetBool("Open", isOpen.Value);
    }
}
