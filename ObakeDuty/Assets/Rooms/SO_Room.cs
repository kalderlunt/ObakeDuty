using UnityEngine;

[CreateAssetMenu(fileName = "New Room", menuName = "Rooms/Room")]
public class SO_Room : ScriptableObject
{
    public string roomName;
    public GameObject prefab;
    public bool doorTop = false;
    public bool doorBottom = false;
    public bool doorLeft = false;
    public bool doorRight = false;
    public int nbDoors { get { return (doorTop ? 1 : 0) + (doorBottom ? 1 : 0) + (doorLeft ? 1 : 0) + (doorRight ? 1 : 0); } }
    public Vector2 rotationOffset = Vector2.zero;
}
