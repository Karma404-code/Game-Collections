using UnityEngine;
using UnityEngine.Tilemaps;

public class ExitCellObject : CellObject
{
    public Tile exitTile;

    public override void Init(Vector2Int pos)
    {
        base.Init(pos);
        GameManager.Instance.board.SetCellTile(base.cellPos, exitTile);
    }

    public override void PlayerEntered()
    {
        GameManager.Instance.GenerateNextLevel();
    }
}
