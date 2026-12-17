using UnityEngine;
using UnityEngine.SceneManagement;

/*---------------------------------------------------*/
/* Este codigo se explica solo, pero basicamente es  */
/* una forma de poder agarrar al player sin usar     */
/* Find object y poder resetear escena               */
/*                                                   */
/* TPFinal - Federico Viel                           */
/*---------------------------------------------------*/
[DefaultExecutionOrder(-100)]
public class GameHandler : MonoBehaviour
{
    public static GameHandler Instance { private set; get; }

    public Player player { get; set; }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }



    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }

    public void GoMenu()
    {
        Application.OpenURL("https://www.playdeadlock.com/cityneversleeps");
        SceneManager.LoadScene(0);
    }


}
