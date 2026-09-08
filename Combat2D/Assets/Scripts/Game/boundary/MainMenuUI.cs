using UnityEngine;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    public GameObject menuPanel;
    public GameObject gameOverPanel;
    public GameObject  HUDPanel;
    public TextMeshProUGUI winnerText;

    void Start()
    {
        ShowMenu();
    }

    public void ShowMenu()
    {
        menuPanel.SetActive(true);
        gameOverPanel.SetActive(false);
        HUDPanel.SetActive(false);
    }

    public void ShowGameOver(string winner)
    {
        HUDPanel.SetActive(false);
        gameOverPanel.SetActive(true);
        winnerText.text = winner + " Wins!";
    }

    public void Hide()
    {
        menuPanel.SetActive(false);
        gameOverPanel.SetActive(false);
        HUDPanel.SetActive(true);
    }

}
