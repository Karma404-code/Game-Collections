using UnityEngine;
using TMPro;

public class RoundUI : MonoBehaviour
{
    public GameObject roundPanel;
    public TextMeshProUGUI roundText;
    public TextMeshProUGUI fightText;
    public TextMeshProUGUI winnerText;
    public TextMeshProUGUI countDownText;

    void Start()
    {
        roundPanel.SetActive(false);
    }

    public void ShowRound(int round)
    {
        roundPanel.SetActive(true);

        fightText.gameObject.SetActive(false);
        winnerText.gameObject.SetActive(false);
        countDownText.gameObject.SetActive(false);

        roundText.text = $"Round {round}";
        roundPanel.gameObject.SetActive(true);
    }

    public void ShowFight()
    {
        roundText.gameObject.SetActive(false);
        fightText.gameObject.SetActive(true);
    }

    public void ShowCountDown(int secondLeft)
    {
        countDownText.gameObject.SetActive(true);
        countDownText.text = secondLeft.ToString();
    }

    public void ShowWinner(string name)
    {
        roundPanel.SetActive(true);
        fightText.gameObject.SetActive(false);
        winnerText.gameObject.SetActive(true);
        winnerText.text = $"{name} Wins!";
    }

    public void HideAll()
    {
        roundPanel.SetActive(false);
    }
}
