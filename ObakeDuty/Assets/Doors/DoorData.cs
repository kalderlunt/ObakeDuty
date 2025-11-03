using Unity.Netcode;
using UnityEngine;

public class DoorData : INetworkSerializable
{
    public Vector3 position;
    public Vector3 rotation;
    
    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref position);
        serializer.SerializeValue(ref rotation);
    }
}
