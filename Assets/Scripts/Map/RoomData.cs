using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "RoomData", menuName = "Scriptable Objects/RoomData")]
public class RoomData : ScriptableObject
{
    public enum RoomType { Normal, Boss, Shop, Treasure}
    public RoomType type;
    public GameObject prefab;
    public bool exitUp;
    public bool exitDown;
    public bool exitLeft;
    public bool exitRight;
    public bool isVisited;
    public Vector2Int gridPosition;
    public int areaIndex;
    List<Enemy> enemies;
    //TODO List<Spawner> spawners;
}
