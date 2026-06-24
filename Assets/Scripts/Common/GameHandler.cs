using UnityEngine;
using UnityEngine.SceneManagement;

//Practicamente se explica solo, pero basicamente es una forma de poder agarrar al player sin usar Find object y poder resetar escena


public class GameHandler : MonoBehaviour
{
    public static GameHandler Instance;

    private int currentLevel;
    public Player player;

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


    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }

    public void GoMenu()
    {
        Application.OpenURL("https://www.leagueoflegends.com/es-es/");
        SceneManager.LoadScene(0);
    }


}
