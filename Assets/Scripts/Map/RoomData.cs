using System.Collections.Generic;
using UnityEngine;

public class RoomData : MonoBehaviour
{
    public enum RoomType { Normal, Boss, Shop, Treasure}
    public RoomType type;
    public List<Door> doors;
    public bool isVisited;
    public Vector2Int gridPosition;
    public int areaIndex;
    List<Enemy> enemies;
    //TODO List<Spawner> spawners;
    private void Awake()
    {
    doors = new List<Door>(GetComponentsInChildren<Door>());
    }
}
