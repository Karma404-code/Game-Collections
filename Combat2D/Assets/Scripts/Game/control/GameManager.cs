using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameState currentState {get; private set;}
    public MainMenuUI mainMenuUI;
    public RoundManager roundManager;
    public static GameManager Instance {get; private set;}

    public bool CanAct => currentState == GameState.Fighting;

    void Awake()
    {
        if (Instance != null) DestroyImmediate(gameObject);
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        TransitionTo(GameState.Menu);
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        mainMenuUI.Hide();
        TransitionTo(GameState.CountDown);
        roundManager.ResetScores();
        roundManager.StartRound();
    }

    public void OnRoundBegan()
    {
        TransitionTo(GameState.Fighting);
    }

    public void OnRoundEnded()
    {
        TransitionTo(GameState.RoundEnd);
    }

    public void OnMatchEnd(string winner)
    {
        TransitionTo(GameState.GameOver);
        mainMenuUI.ShowGameOver(winner);
    }

    public void ReturnToMenu()
    {
        TransitionTo(GameState.Menu);
        mainMenuUI.ShowMenu();
    }

    public void OnPause()
    {
        roundManager.OnPause();
        // mainMenuUI.ShowMenu();
    }

    public void OnResume()
    {
        roundManager.OnResume();
        // mainMenuUI.Hide();
    }

    public void OnQuit()
    {
        Application.Quit();
    }

    void TransitionTo(GameState next) { currentState = next; }

}
