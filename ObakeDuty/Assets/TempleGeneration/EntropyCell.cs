using System.Collections.Generic;
using UnityEngine;

public class EntropyCell // Can't be a Struct because i need reference semantics
{
    public Vector2Int position;
    public Vector2 rotationOffset = Vector2.zero;
    public SO_Room finalRoom;
    public List<SO_Room> possibleRooms;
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
        set
        {
            doorTop = (value & 1) != 0;
            doorRight = (value & 2) != 0;
            doorBottom = (value & 4) != 0;
            doorLeft = (value & 8) != 0;
        }
    }

    public void AddDoor(byte hash)
    {
        doorTop = doorTop || (hash & 1) != 0;
        doorRight = doorRight || (hash & 2) != 0;
        doorBottom = doorBottom || (hash & 4) != 0;
        doorLeft = doorLeft || (hash & 8) != 0;
    }
    
    public bool collapsed => finalRoom != null;
}
