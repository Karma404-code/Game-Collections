using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{

    public PlayerController player;
    public BoardManager board;
    public UIDocument UIDoc;

    public static GameManager Instance { get; private set; }
    public TurnManager turnManager { get; private set; }

    int level;
    int foodAmount;
    int movementCost = 2;
    Label foodLabel, LevelLabel;
    Vector2Int spawnPoint = new Vector2Int(1, 1);

    VisualElement gameOverPanel;
    Label gameOverMessage;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        gameOverPanel = UIDoc.rootVisualElement.Q<VisualElement>("GameOverPanel");
        foodLabel = UIDoc.rootVisualElement.Q<Label>("FoodLabel");
        LevelLabel = UIDoc.rootVisualElement.Q<Label>("LevelLabel");
        gameOverMessage = gameOverPanel.Q<Label>("GameOverMessage");

        turnManager = new TurnManager();
        turnManager.OnTick += OnEveryTurn;
        StartNewGame();
    }

    public void StartNewGame()
    {
        level = 0;
        foodAmount = 100;
        foodLabel.text = "Food: " + foodAmount;
        gameOverPanel.style.visibility = Visibility.Hidden;
        GenerateNextLevel();
    }

    void OnEveryTurn()
    {
        ChangeFoodAmount(-movementCost);
    }

    public void ChangeFoodAmount(int amount)
    {
        foodAmount += amount;
        foodLabel.text = "Food: " + foodAmount;
        if (foodAmount <= 0)
        {
            player.GameOver();
            gameOverPanel.style.visibility = Visibility.Visible;
            gameOverMessage.text = "Game Over!\n\nYou traveled through " + level + " levels";
            gameOverMessage.text += "\n\npress Q to restart game";
        }
    }

    public void GenerateNextLevel()
    {
        board.Clear();
        board.Init();
        player.Spawn(board, spawnPoint);

        level++;
        LevelLabel.text = "Level: " + level;
    }
}
