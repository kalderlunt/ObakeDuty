using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EntropyCell : IEquatable<EntropyCell> // Can't be a Struct because i need reference semantics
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
    
    public bool isArtefactRoom = false;
    
    public bool collapsed => finalRoom != null;

    
    // Equatable members (don't ask me how those work)
    
    public bool Equals(EntropyCell other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return position.Equals(other.position) && rotationOffset.Equals(other.rotationOffset) && Equals(finalRoom, other.finalRoom) && Equals(possibleRooms, other.possibleRooms) && doorTop == other.doorTop && doorRight == other.doorRight && doorBottom == other.doorBottom && doorLeft == other.doorLeft && isArtefactRoom == other.isArtefactRoom;
    }

    public override bool Equals(object obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((EntropyCell)obj);
    }

    public override int GetHashCode()
    {
        var hashCode = new HashCode();
        hashCode.Add(position);
        hashCode.Add(rotationOffset);
        hashCode.Add(finalRoom);
        hashCode.Add(possibleRooms);
        hashCode.Add(doorTop);
        hashCode.Add(doorRight);
        hashCode.Add(doorBottom);
        hashCode.Add(doorLeft);
        hashCode.Add(isArtefactRoom);
        return hashCode.ToHashCode();
    }
}
