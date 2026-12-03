// Autorzy:     Piotr Cymerkiewicz- 211417
//              Robert Bukowski - 171847

using UnityEngine;

public enum GameState { GS_GAME, GS_PAUSEMENU, LEVEL_COMPLETED, GAME_OVER }

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public GameState currentGameState = GameState.GS_PAUSEMENU;
    private int score = 0;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Debug.LogError("Duplikat GameManager", gameObject);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (currentGameState == GameState.GS_GAME)
            {
                PauseMenu();
            }
            else if (currentGameState == GameState.GS_PAUSEMENU)
            {
                InGame();
            }
        }
    }

    public void SetGameState(GameState newGameState)
    {
        currentGameState = newGameState;
    }

    public void PauseMenu()
    {
        SetGameState(GameState.GS_PAUSEMENU);
    }

    public void InGame()
    {
        SetGameState(GameState.GS_GAME);
    }

    public void LevelCompleted()
    {
        SetGameState(GameState.LEVEL_COMPLETED);
    }

    public void GameOver()
    {
        SetGameState(GameState.GAME_OVER);
    }

    public void AddPoints(int points)
    {
        score += points;
        Debug.Log($"Punkty: {score}");
    }
}