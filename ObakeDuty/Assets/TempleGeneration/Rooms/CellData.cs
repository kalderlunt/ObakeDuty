using Unity.Netcode;
using UnityEngine;

public class CellData : INetworkSerializable
{
    public Vector3 position;
    public Vector3 rotation;
    public int roomID;
    public bool isArtefactRoom;

    public DoorData[] doorDatas;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref position);
        serializer.SerializeValue(ref rotation);
        serializer.SerializeValue(ref roomID);
        serializer.SerializeValue(ref isArtefactRoom);
        serializer.SerializeValue(ref  doorDatas);
    }
}
