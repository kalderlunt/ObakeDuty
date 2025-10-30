using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class Artefact : NetworkBehaviour
{
    [SerializeField] private BoxCollider triggerZone;
    [SerializeField] private GameObject artefactVisual;
    private bool isActive = true;
    private List<PlayerPickArtefact> players = new List<PlayerPickArtefact>();

    public void OnTriggerEnter(Collider other)
    {
        if (!IsOwner) return;
        
        
        PlayerPickArtefact player = other.GetComponent<PlayerPickArtefact>();
        if (player != null && !players.Contains(player))
        {
            players.Add(player);
            player.onArtefactPicked += OnArtefactPicked;
            
            if (!isActive) return;
            
            player.ArtefactZoneEnter();
        }
    }
    
    public void OnTriggerExit(Collider other)
    {
        if (!IsOwner) return;
        
        PlayerPickArtefact player = other.GetComponent<PlayerPickArtefact>();
        if (player != null && players.Contains(player))
        {
            players.Remove(player);
            player.onArtefactPicked -= OnArtefactPicked;
            
            if (!isActive) return;
            
            player.ArtefactZoneExit();
        }
    }

    private void OnArtefactPicked(PlayerPickArtefact player)
    {
        if (!IsOwner) return;

        isActive = false;
        artefactVisual?.SetActive(false);
        
        foreach (PlayerPickArtefact player2 in players)
        {
            player2.ArtefactZoneExit();
        }
        player.onDeath += OnPlayerDeath;
        player.hasArtefact = true;
    }

    private void OnPlayerDeath(PlayerPickArtefact player)
    {
        if (!IsOwner) return;
        
        isActive = true;
        artefactVisual?.SetActive(true);
        
        player.onDeath -= OnPlayerDeath;
        player.hasArtefact = false;
        
        foreach (PlayerPickArtefact player2 in players)
        {
            player2.ArtefactZoneEnter();
        }
    }
    
    
    
}
