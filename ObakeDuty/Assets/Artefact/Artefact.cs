using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class Artefact : MonoBehaviour
{
    [SerializeField] private BoxCollider triggerZone;
    [SerializeField] private GameObject artefactVisual;
    private bool isActive = true;
    private List<PlayerPickArtefact> players = new List<PlayerPickArtefact>();

    public void Start()
    {
        //Debug.Log("Artefact Start");
        triggerZone.GetComponent<TriggerRelay>().onTriggerEnter += OnTriggerEnter;
        triggerZone.GetComponent<TriggerRelay>().onTriggerExit += OnTriggerExit;
    }

    public void OnTriggerEnter(Collider other)
    {
        //Debug.Log("Artefact OnTriggerEnter");
        ArtefactRelay relay = other.GetComponent<ArtefactRelay>();

        if (relay == null) return;
        
        PlayerPickArtefact player = relay.GetPlayerPickArtefact();
        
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
        //Debug.Log("Artefact OnTriggerExit");
        ArtefactRelay relay = other.GetComponent<ArtefactRelay>();

        if (relay == null) return;
        
        PlayerPickArtefact player = relay.GetPlayerPickArtefact();
        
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
        isActive = false;
        artefactVisual?.SetActive(false);
        
        foreach (PlayerPickArtefact player2 in players)
        {
            player2.ArtefactZoneExit();
        }
        player.onDeath += OnPlayerDeath;
        player.hasArtefact.Value = true;
    }

    private void OnPlayerDeath(PlayerPickArtefact player)
    {
        isActive = true;
        artefactVisual?.SetActive(true);

        player.onDeath -= OnPlayerDeath;
        player.hasArtefact.Value = false;

        foreach (PlayerPickArtefact player2 in players)
        {
            player2.ArtefactZoneEnter();
        }
    }
}
