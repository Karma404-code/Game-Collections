using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WorldGenerator : MonoBehaviour
{
    public Tilemap groundTilemap;
    public Tilemap waterTilemap;
    public Tilemap environmentTilemap;

    public TileBase waterTile;
    public TileBase grassTile;
    public TileBase darkGrassTile;
    public TileBase sandTile;
    // public TileBase cliffTile;
    // public TileBase oakTreeTile;
    public TileBase borderTile;

    public int width = 100;
    public int height = 100;

    public float terrainNoiseScale = 0.1f;

    public List<GameObject> items;
    private List<Vector3Int> validPosition = new List<Vector3Int>();

    void Start()
    {
        GenerateWorld();
        SpawnItems();
    }

    void GenerateWorld()
    {
        groundTilemap.ClearAllTiles();
        waterTilemap.ClearAllTiles();
        environmentTilemap.ClearAllTiles();

        for (int x = -width / 2; x < width / 2; x++)
        {
            for (int y = -height / 2; y < height / 2; y++)
            {
                float terrainNoiseVal = Mathf.PerlinNoise(x * terrainNoiseScale, y * terrainNoiseScale);

                Vector3Int tilePos = new Vector3Int(x, y, 0);

                bool isEdge = Mathf.Abs(x) >= width / 2 - 1 || Mathf.Abs(y) >= height / 2 - 1;
                if (isEdge)
                {

                    waterTilemap.SetTile(tilePos, borderTile);
                    continue;
                }

                if (terrainNoiseVal >= 0.4f)
                {
                    if (terrainNoiseVal > 0.7f)
                    {
                        groundTilemap.SetTile(tilePos, darkGrassTile);
                    }
                    else if (terrainNoiseVal > 0.6f)
                    {
                        groundTilemap.SetTile(tilePos, grassTile);
                        validPosition.Add(tilePos);
                    }
                    else
                    {
                        groundTilemap.SetTile(tilePos, sandTile);
                    }
                    validPosition.Add(tilePos);
                }
                else
                {
                    waterTilemap.SetTile(tilePos, waterTile);
                }
            }
        }
    }

    public Vector3 SpawnPosition()
    {
        return validPosition[Random.Range(0,validPosition.Count)];
    }

    void SpawnItems()
    {
        for (int i = 0; i < 100; i ++)
        {
            Instantiate(items[Random.Range(0, items.Count)],
                        validPosition[Random.Range(0, validPosition.Count)],
                        Quaternion.identity);
        }
    }
}
