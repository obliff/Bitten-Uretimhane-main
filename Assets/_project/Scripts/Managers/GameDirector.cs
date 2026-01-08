using System.Collections;
using UnityEngine;

public class GameDirector : MonoBehaviour
{
    public LevelManager levelManager;
    public FXManager fXManager;
    public AudioManager audioManager;
    public TimerManager timerManager;
    public Player player;

    public UIManager uIManager;

    public GameState gameState;

    public float timeScale;


    private void Start()
    {        
        uIManager.ShowMainMenu();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            PlayerPrefs.SetInt("LastReachedLevel", 1);
            RestartLevel();
        }
        if (Input.GetKeyDown(KeyCode.O))
        {
            LoadNextLevel();
        }
        if (Input.GetKeyDown(KeyCode.I))
        {
            LoadPreviousLevel();
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            StartCoroutine(BulletTimeCoroutine());
        }
    }

    IEnumerator BulletTimeCoroutine()
    {
        Time.timeScale = .3f;
        yield return new WaitForSeconds(2 * .3f);
        Time.timeScale = 1;
    }
    public void RestartLevel()
    {
        Invoke(nameof(StartLevelDelayed), 1);
        levelManager.RestartLevelManager();
        player.RestartPlayer();
        audioManager.PlayAmbientSound();
        timerManager.RestartTimerManager(levelManager.GetCurrentLevelTime());        
    }

    void StartLevelDelayed()
    {
        gameState = GameState.GamePlay;
        uIManager.ShowInGameUI();
    }

    public void LevelCompleted()
    {
        gameState = GameState.Win;
        uIManager.ShowWinUI();
        audioManager.StopAmbientSound();
        PlayerPrefs.SetInt("LastReachedLevel", levelManager.levelNo + 1);
    }

    public void LevelFailed(float delay)
    {
        gameState = GameState.Lose;
        uIManager.ShowFailUI(delay);
        audioManager.StopAmbientSound();
    }


    void LoadPreviousLevel()
    {
        levelManager.levelNo--;
        RestartLevel();
    }
    public void LoadNextLevel()
    {
        levelManager.levelNo++;
        RestartLevel();
    }
}

public enum GameState
{
    MainMenu,
    GamePlay,
    Win,
    Lose,
}