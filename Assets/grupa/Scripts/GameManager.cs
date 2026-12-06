// Imię Nazwisko
using UnityEngine;

namespace grupa
{
    public enum GameState
    {
        GS_GAME,
        GS_PAUSEMENU,
        GS_LEVELCOMPLETED,
        GS_GAME_OVER
    }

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
                Debug.LogError("Duplicated Game Manager", gameObject);
            }
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (currentGameState == GameState.GS_PAUSEMENU)
                {
                    InGame();
                }
                else
                {
                    PauseMenu();
                }
            }
        }

        void SetGameState(GameState newGameState)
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
            SetGameState(GameState.GS_LEVELCOMPLETED);
        }

        public void GameOver()
        {
            SetGameState(GameState.GS_GAME_OVER);
        }

        public void AddPoints(int points)
        {
            score += points;
            Debug.Log("Score: " + score);
        }
    }
}