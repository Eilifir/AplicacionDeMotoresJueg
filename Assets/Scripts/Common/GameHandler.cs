using UnityEngine;
using UnityEngine.SceneManagement;
//Practicamente se explica solo, pero basicamente es una forma de poder agarrar al player sin usar Find object y poder resetar escena


public class GameHandler : MonoBehaviour
{
    public static GameHandler Instance;

    private int currentLevel;
    [SerializeField] private Player player;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public Player GetPlayer() 
    {
        return player;
    }

    public void RestartLevel() 
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    //public void NextLevel() { } Kinda useless since we only have main menu and the level
}
