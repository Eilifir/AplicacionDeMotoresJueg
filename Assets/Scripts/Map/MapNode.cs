using System.Collections.Generic;
using UnityEngine;

public class MapNode
{
    public RoomData roomData;
    public Vector2Int position;
    public Vector2Int size;
    public List<MapNode> neighbourRooms;

    public MapNode(RoomData roomData, Vector2Int position)
    {
        this.roomData = roomData;
        this.position = position;
        neighbourRooms = new List<MapNode>();
    }
}
