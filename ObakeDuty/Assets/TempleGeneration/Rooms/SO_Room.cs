using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Room", menuName = "Rooms/Room")]
public class SO_Room : ScriptableObject
{
    public string roomName;
    public List<GameObject> prefab;
    public bool doorTop = false;
    public bool doorRight = false;
    public bool doorBottom = false;
    public bool doorLeft = false;
    public byte doorsHash
    {
        get
        {
            byte hash = 0;
            if (doorTop) hash |= 1;
            if (doorRight) hash |= 2;
            if (doorBottom) hash |= 4;
            if (doorLeft) hash |= 8;
            return hash;
        }
    }
    
    public int nbDoors { get { return (doorTop ? 1 : 0) + (doorBottom ? 1 : 0) + (doorLeft ? 1 : 0) + (doorRight ? 1 : 0); } }
}
