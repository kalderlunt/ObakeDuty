using System;
using Player;
using UnityEngine;

public class PlayerPickArtefact : PlayerController
{
    [SerializeField] private float maxPickupCooldown = 5f;
    private float pickupCooldown = 5f;
    private bool canPickupArtefact = false;
    private bool startTimer = false;
    public bool hasArtefact = false;
    public Action<PlayerPickArtefact> onArtefactPicked;
    public Action<PlayerPickArtefact> onDeath;

    private void Awake()
    {
        if (!IsOwner) return;
        
        NetworkManager.OnClientDisconnectCallback += (ulong clientId) =>
        {
            OnPlayerDeath();
        };
    }

    public void ArtefactZoneEnter()
    {
        if (!IsOwner) return;
        
        canPickupArtefact = true;
    }

    public void ArtefactZoneExit()
    {
        if (!IsOwner) return;
        
        onArtefactPicked = null;
        canPickupArtefact = false;
        pickupCooldown = maxPickupCooldown;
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
        // Implement artefact pickup logic here
        if (canPickupArtefact && state)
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
