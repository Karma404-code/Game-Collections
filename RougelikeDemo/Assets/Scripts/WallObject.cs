using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WallObject : CellObject
{
    [System.Serializable]
    public class Wall
    {
        public Tile obstacleTile;
        public Tile damagedObstacleTile;
    }

    public List<Wall> walls;
    public int health = 8;

    Tile floorTile;
    int damage = 2;
    int index;

    public override void Init(Vector2Int pos)
    {
        base.Init(pos);
        floorTile = GameManager.Instance.board.GetCellTile(base.cellPos);
        index = Random.Range(0, walls.Count);
        GameManager.Instance.board.SetCellTile(base.cellPos, walls[index].obstacleTile);
    }

    public override bool PlayerCanEnter()
    {
        if (health >= 1 && health < 5)
        {
            GameManager.Instance.board.SetCellTile(base.cellPos, walls[index].damagedObstacleTile);
        }

        if (health <= 0) {
            DestroyWall();
            return true;
        }

        health -= damage;
        return false;
    }

    void DestroyWall()
    {
        GameManager.Instance.board.SetCellTile(base.cellPos, floorTile);
        Destroy(gameObject);
    }
}
