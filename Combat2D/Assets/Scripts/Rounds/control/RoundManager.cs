using UnityEngine;

public class RoundManager : MonoBehaviour
{
    [SerializeField] private RoundUI roundUI;
    [SerializeField] private float roundStartDelay = 0.75f;
    [SerializeField] private float fightTextDuration = 0.5f;

    public FighterStateMachine playerOne;
    public FighterStateMachine playerTwo;
    public int roundToWin = 3;

    private int playerOneScore = 0;
    private int playerTwoScore = 0;
    public int currentRound;
    private bool roundActive = false;
    private string winner;

    // void Start() => StartRound();

    public void StartRound()
    {
        playerOne.ResetFighter(new Vector3(-25, -12, 0));
        playerTwo.ResetFighter(new Vector3(25, -12, 0));

        roundUI.ShowRound(currentRound);
        Invoke(nameof(ShowFight), roundStartDelay);
    }

    public void ShowFight()
    {
        roundUI.ShowFight();
        Invoke(nameof(BeginRound), fightTextDuration);
    }

    public void BeginRound()
    {
        roundUI.HideAll();
        roundActive = true;
        GameManager.Instance?.OnRoundBegan();
    }

    void EndRound(FighterStateMachine loser)
    {
        roundActive = false;
        GameManager.Instance.OnRoundEnded();

        if (loser == playerOne) {
            playerTwo.ResetFighter(playerTwo.transform.position);
            winner = "Player Two";
            playerTwoScore++;
        } else {
            playerOne.ResetFighter(playerOne.transform.position);
            winner = "Player One";
            playerOneScore++;
        }
        roundUI.ShowWinner(winner);
        Invoke(nameof(CheckMatchEnd), 2f);
    }

    void CheckMatchEnd()
    {
        CancelInvoke();
        if (playerOneScore >= roundToWin || playerTwoScore >= roundToWin)
        {
            GameManager.Instance?.OnMatchEnd(winner);
            roundUI.HideAll();
            Time.timeScale = 0f;
        }
        else
        {
            currentRound++;
            StartRound();
        }
    }

    public void OnFighterDeath(FighterStateMachine dead)
    {
        if (!roundActive) return;
        EndRound(dead);
    }

    public void ResetScores()
    {
        playerOneScore = 0;
        playerTwoScore = 0;
        currentRound = 1;
        CancelInvoke();
        roundActive = false;
    }

    public void OnResume()
    {
        roundActive = true;
        Time.timeScale = 1f;
    }

    public void OnPause()
    {
        roundActive = false;
        Time.timeScale = 0f;
    }
}
