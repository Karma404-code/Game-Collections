using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BoardManager : MonoBehaviour
{
    [System.Serializable]
    public class CellData
    {
        public bool Passable;
        public CellObject ContainedObject;
    }

    public int width, height;
    public int minFood, maxFood;
    public Tile[] groundTiles;
    public Tile[] wallTiles;
    public List<FoodObject> foodPrefabs;
    public List<EnemyObject> enemyPrefabs;
    public WallObject wallPrefab;
    public ExitCellObject exitPrefab;

    Grid grid;
    CellData[,] m_BoardData;
    Tilemap tilemap;
    List<Vector2Int> emptyCells;

    public void Init()
    {
        grid = GetComponentInChildren<Grid>();
        tilemap = GetComponentInChildren<Tilemap>();
        m_BoardData = new CellData[width, height];
        emptyCells = new List<Vector2Int>();

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Tile tile;
                m_BoardData[x, y] = new CellData();

                if ((x >= width - 1 || x == 0) || (y >= height - 1) || y == 0 )
                {
                    tile = wallTiles[Random.Range(0, wallTiles.Length)];
                    m_BoardData[x, y].Passable = false;
                } else
                {
                    tile = groundTiles[Random.Range(0, groundTiles.Length)];
                    m_BoardData[x, y].Passable = true;
                    emptyCells.Add(new Vector2Int(x, y));
                }

                tilemap.SetTile(new Vector3Int(x, y, 0), tile);
            }
        }
        SpawnExitPoint();
        GenerateWall();
        SpawnEnemies();
        GenerateFood();
    }

    public Vector3 CellToWorldPosition(Vector2Int cellPos)
    {
        return grid.CellToWorld((Vector3Int)cellPos) + new Vector3(0.5f, 0.5f, 0);
    }

    public bool Passable(Vector2Int cellPos)
    {
        return m_BoardData[cellPos.x, cellPos.y].Passable;
    }

    public CellData GetCellData(Vector2Int pos)
    {
        return m_BoardData[pos.x, pos.y];
    }

    void AddObject(Vector2Int pos, CellObject obj)
    {
        CellData cell = GetCellData(pos);
        obj.transform.position = CellToWorldPosition(pos);
        cell.ContainedObject = obj;
        obj.Init(pos);
    }

    void GenerateFood()
    {
        int foodCount = Random.Range(minFood, maxFood + 1);
        for (int i = 0; i < foodCount; i++)
        {
            Vector2Int pos = emptyCells[Random.Range(1, emptyCells.Count)];
            emptyCells.Remove(pos);

            FoodObject food = Instantiate(foodPrefabs[Random.Range(0, foodPrefabs.Count)]);
            AddObject(pos, food);
        }
    }

    void GenerateWall()
    {
        int wallCount = Random.Range(0, 6);
        for (int i = 0; i < wallCount; i++)
        {
            Vector2Int pos = emptyCells[Random.Range(1, emptyCells.Count)];
            emptyCells.Remove(pos);

            WallObject newWall = Instantiate(wallPrefab);
            AddObject(pos, newWall);
        }
    }

    public void SetCellTile(Vector2Int pos, Tile tile)
    {
        tilemap.SetTile(new Vector3Int(pos.x, pos.y, 0), tile);
    }

    public Tile GetCellTile(Vector2Int pos)
    {
        return tilemap.GetTile<Tile>(new Vector3Int(pos.x, pos.y, 0));
    }

    void SpawnExitPoint()
    {
        Vector2Int pos = new Vector2Int(width-2, height-2);
        emptyCells.Remove(pos);
        ExitCellObject exit = Instantiate(exitPrefab);
        AddObject(pos, exit);
    }

    public void Clear()
    {
        if (m_BoardData == null) return;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var cellData = m_BoardData[x, y];

                if (cellData.ContainedObject != null)
                {
                    Destroy(cellData.ContainedObject.gameObject);
                }

                SetCellTile(new Vector2Int(x, y), null);
            }
        }
    }

    void SpawnEnemies()
    {
        int enemyCount = Random.Range(0, 4);
        for (int i = 0; i < enemyCount; i++)
        {
            Vector2Int enemySpawnPoint = emptyCells[Random.Range(0, emptyCells.Count)];
            emptyCells.Remove(enemySpawnPoint);
            EnemyObject enemy = Instantiate(enemyPrefabs[Random.Range(0, enemyPrefabs.Count)]);

            AddObject(enemySpawnPoint, enemy);
        }
    }
}
