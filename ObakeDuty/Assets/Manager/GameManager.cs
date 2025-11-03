using Unity.Netcode;
using UnityEngine;

public class GameManager : NetworkBehaviour
{
    public static GameManager instance;
    public NetworkVariable<int> artefactCount = new();
    private int totalArtefacts = 3;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void RedeemArtefact()
    {
        artefactCount.Value++;
        if (artefactCount.Value >= totalArtefacts)
        {
            //END GAME HERE
        }
        
        //UPDATE DISPLAYS
    }
}
