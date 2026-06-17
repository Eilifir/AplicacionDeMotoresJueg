using UnityEngine;
public class Door : MonoBehaviour
{
    public enum Direction { North, South, East, West }
    public Direction direction;
    public bool isConnected;
}
