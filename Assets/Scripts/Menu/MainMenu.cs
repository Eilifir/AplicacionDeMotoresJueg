using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject mainMenu;


    public void PlayGame()
    {
        SceneManager.LoadScene("Lvl1");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}

