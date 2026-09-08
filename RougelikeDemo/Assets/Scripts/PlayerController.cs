using UnityEngine;

public class PlayerController : MonoBehaviour
{
    BoardManager boardManager;
    Vector2Int currentPos = new Vector2Int(1, 1);
    bool gameOver = false;
    Animator anim;

    void Awake()
    {
        anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (gameOver)
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                GameManager.Instance.StartNewGame();
            }
            return;
        }
        Move();
    }

    public void GameOver()
    {
        gameOver = true;
    }

    public void Spawn(BoardManager manager, Vector2Int spawnPoint)
    {
        gameOver = false;
        boardManager = manager;
        currentPos = spawnPoint;

        Draw(spawnPoint);
    }

    void Draw(Vector2Int currentPos)
    {
        transform.position = boardManager.CellToWorldPosition(currentPos);
    }

    void Move()
    {
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");
        Vector2Int newPos = currentPos;

        if (Input.GetButtonDown("Horizontal") || Input.GetButtonDown("Vertical"))
        {
            if (inputX > 0)
            {
                newPos = new Vector2Int(currentPos.x + 1, currentPos.y);
            } else if (inputX < 0)
            {
                newPos = new Vector2Int(currentPos.x - 1, currentPos.y);
            } else if (inputY > 0)
            {
                newPos = new Vector2Int(currentPos.x, currentPos.y + 1);
            } else if (inputY < 0)
            {
                newPos = new Vector2Int(currentPos.x, currentPos.y - 1);
            }
        }

        if (!newPos.Equals(currentPos) && boardManager.Passable(newPos))
        {
            GameManager.Instance.turnManager.Tick();
            BoardManager.CellData cellData = boardManager.GetCellData(newPos);
            if (cellData.ContainedObject == null)
            {
                currentPos = newPos;
                Draw(currentPos);
            } else if (cellData.ContainedObject.PlayerCanEnter())
            {
                currentPos = newPos;
                Draw(currentPos);
                cellData.ContainedObject.PlayerEntered();
            } else
            {
                anim.SetTrigger("Attack");
            }
        }
    }



}
