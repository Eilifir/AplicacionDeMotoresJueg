using System.Collections.Generic;
using UnityEngine;
using System.Linq;

[System.Serializable]
public class RoomDataList { public List<RoomData> rooms; }
public class MapGenerator : MonoBehaviour
{
    [SerializeField] private int maxTries;
    [SerializeField] private int totalRoomsToSpawn;
    [SerializeField] private int bossRooms;
    private int currentAreaIndex = 0;
    [SerializeField] private GameObject startingRoomPrefab;
    [SerializeField] private List<RoomData> bossRoomsList;
    [SerializeField] private List<RoomDataList> normalRoomsByArea;
    private Dictionary<Vector2Int, MapNode> grid = new Dictionary<Vector2Int, MapNode>();

    private void Start()
    {
        GenerateMap();
    }

    private void GenerateMap()
    {
        Vector2Int startPos;
        GenerateArea(0, Vector2Int.zero);
        startPos = GetAreaBounds(0, Vector2Int.up) + Vector2Int.up;
        currentAreaIndex = 1;
        GenerateArea(1, startPos);
        startPos = GetAreaBounds(0, Vector2Int.left) + Vector2Int.left;
        currentAreaIndex = 2;
        GenerateArea(2, startPos);
        startPos = GetAreaBounds(0, Vector2Int.down) + Vector2Int.down;
        currentAreaIndex = 3;
        GenerateArea(3, startPos);
    }

    private void GenerateArea(int areaIndex, Vector2Int startPosition)
    {
        int currentTry = 0;
        int numberOfRoomsSpawned = 0;
        if (areaIndex == 0)
        {
            TryPlaceRoom(startingRoomPrefab.GetComponent<RoomData>(), startPosition);
            numberOfRoomsSpawned++;
        }
        else
        {
            RoomData firstRoom = normalRoomsByArea[areaIndex].rooms[Random.Range(0, normalRoomsByArea[areaIndex].rooms.Count)];
            TryPlaceRoom(firstRoom, startPosition);
            numberOfRoomsSpawned++;
        }
        List<MapNode> areaNodes = grid.Values.ToList().Where(n => n.areaIndex == areaIndex).ToList(); //Filter map nodes to the area index
        while (currentTry < maxTries && numberOfRoomsSpawned <= totalRoomsToSpawn / 4)
        {
            currentTry++;
            MapNode randomNode = areaNodes[Random.Range(0, areaNodes.Count)];            //Grab a random room already placed
            RoomData currentRoom = randomNode.roomData;
            Door freeDoor = GetRandomFreeDoor(currentRoom); //get a free door from this room
            if(freeDoor == null) continue;
            RoomData newRoom = normalRoomsByArea[areaIndex].rooms[Random.Range(0, normalRoomsByArea[areaIndex].rooms.Count)]; //grab a new room to spawn from the list
            Door.Direction oppositeDir = GetOppositeDirection(freeDoor.direction);  //search for a compatible door
            Door newRoomDoor = GetDoorByDirection(newRoom, oppositeDir);
            if(newRoomDoor == null) continue;
            Vector2Int newPosition = Vector2Int.RoundToInt(freeDoor.transform.position) - Vector2Int.RoundToInt(newRoomDoor.transform.localPosition);    //calculate it's position
            if(TryPlaceRoom(newRoom, newPosition))
            {
                freeDoor.isConnected = true;
                newRoomDoor.isConnected = true;
                numberOfRoomsSpawned++;
            }
        }
    }

    private Vector2Int GetAreaBounds(int areaIndex, Vector2Int direction)
    {
        Vector2Int extreme = grid.Values.ToList().First(n => n.areaIndex == areaIndex).position;
        foreach (var node in grid)
        {
            if(node.Value.areaIndex != areaIndex) continue;
            if(direction == Vector2Int.up)
            {
                if (node.Value.position.y > extreme.y)
                    extreme.y = node.Value.position.y;
            }
            if (direction == Vector2Int.down)
            {
                if (node.Value.position.y < extreme.y)
                    extreme.y = node.Value.position.y;
            }
            if (direction == Vector2Int.right)
            {
                if (node.Value.position.x > extreme.x)
                    extreme.x = node.Value.position.x;
            }
            if (direction == Vector2Int.left)
            {
                if (node.Value.position.x < extreme.x)
                    extreme.x = node.Value.position.x;
            }
        }
        return extreme;
    }

    private bool TryPlaceRoom(RoomData room, Vector2Int position)
    {
        if (grid.ContainsKey(position))
            return false;
        Vector3 pos = new Vector3(position.x, position.y);
        Instantiate(room.gameObject, pos, Quaternion.identity);
        MapNode node = new MapNode(room, position, currentAreaIndex);
        grid.Add(position, node);
        return true;
    }
    private Door GetRandomFreeDoor(RoomData room)
    {
        List<Door> freeDoors = new List<Door>();
        Door[] doorsInTheRoom = room.GetComponentsInChildren<Door>();
        foreach(Door door in doorsInTheRoom)
        {
            if (door.isConnected == false) freeDoors.Add(door);
        }
        if (freeDoors.Count == 0)
            return null;
        return freeDoors[Random.Range(0, freeDoors.Count)];
    }
    private Door.Direction GetOppositeDirection(Door.Direction direction)
    {
        switch (direction)
        {
            case Door.Direction.North: return Door.Direction.South;
            case Door.Direction.South: return Door.Direction.North;
            case Door.Direction.East: return Door.Direction.West;
            case Door.Direction.West: return Door.Direction.East;
            default: return direction;
        }
    }
    private Door GetDoorByDirection(RoomData room, Door.Direction direction)
    {
        Door[] doorsInNewRoom = room.GetComponentsInChildren<Door>();
        foreach (Door d in doorsInNewRoom)
        {
            if(d.direction == direction) return d;
        }
        return null;
    }
}