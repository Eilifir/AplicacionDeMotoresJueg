using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "MapNode", menuName = "Scriptable Objects/MapNode")]
public class MapNode : ScriptableObject
{
    public RoomData roomData;
    public Vector2Int position;
    public Vector2Int size;
    public List<RoomData> neighbourRooms;
}
