using System;
using Player;
using Unity.Netcode;
using UnityEngine;

public class PlayerPickArtefact : PlayerController
{
    [SerializeField] private float maxPickupCooldown = 5f;
    private float pickupCooldown = 5f;
    private bool canPickupArtefact = false;
    private bool startTimer = false;
    public NetworkVariable<bool> hasArtefact = new (false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    public Action<PlayerPickArtefact> onArtefactPicked;
    public Action<PlayerPickArtefact> onDeath;

    private void Awake()
    {
        hasArtefact.Value = false;
        
        if (!IsOwner) return;
        
        NetworkManager.OnClientDisconnectCallback += (ulong clientId) =>
        {
            OnPlayerDeath();
        };
    }

    public void ArtefactZoneEnter()
    {
        if (!IsOwner) return;
        
        //Debug.Log("[PlayerPickArtefact] ArtefactZoneEnter");
        
        canPickupArtefact = true;
    }

    public void ArtefactZoneExit()
    {
        if (!IsOwner) return;
        
        //Debug.Log("[PlayerPickArtefact] ArtefactZoneExit");
        
        onArtefactPicked = null;
        TryPickup(false);
    }

    public void Update()
    {
        if (!IsOwner) return;
        
        if (!canPickupArtefact || !startTimer) return;
        
        if (pickupCooldown > 0)
        {
            pickupCooldown -= Time.deltaTime;
            
            if (pickupCooldown <= 0) // Do once when cooldown ends
            {
                // Implement cooldown end logic here
                onArtefactPicked?.Invoke(this);
            }
        }
    }
    
    public void TryPickup(bool state)
    {
        //Debug.Log("[PlayerPickArtefact] TryPickup : " + state);
        
        // Implement artefact pickup logic here
        if (!hasArtefact.Value && canPickupArtefact && state)
        {
            startTimer = true;
        }
        else
        {
            startTimer = false;
            pickupCooldown = maxPickupCooldown;
        }
    }

    public void OnPlayerDeath() // To be called when the player dies or disconnects  TODO : call this when death
    {
        if (!IsOwner) return;
        
        onDeath.Invoke(this);
    }
}
