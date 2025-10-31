using UnityEngine;
using UnityEngine.Events;

public class ArtefactRelay : MonoBehaviour
{
    [SerializeField] private PlayerPickArtefact playerPickArtefact;

    public PlayerPickArtefact GetPlayerPickArtefact()
    {
        return playerPickArtefact;
    }
}
