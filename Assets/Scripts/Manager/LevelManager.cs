using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); 
            return;
        }

        Instance = this;


        DontDestroyOnLoad(gameObject);
    }


    public void GoToNextLevel(LevelWon data)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }


    public void RestartCurrentLevel(PlayerDied data)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnEnable()
    {
        EventManager<GameEvent>.Subscribe<LevelWon>(GameEvent.LevelWon, GoToNextLevel);
        EventManager<GameEvent>.Subscribe<PlayerDied>(GameEvent.PlayerDied, RestartCurrentLevel);
    }
    private void OnDisable()
    {
        EventManager<GameEvent>.Unsubscribe<LevelWon>(GameEvent.LevelWon, GoToNextLevel);
        EventManager<GameEvent>.Unsubscribe<PlayerDied>(GameEvent.PlayerDied, RestartCurrentLevel);
    }
}