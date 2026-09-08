using System;
using UnityEngine;

public class TetrisBlock : MonoBehaviour
{
    public Vector3 rotationPoint;
    private float previousTime;
    private float fallTime = 0.8f;
    public static int height = 20;
    public static int width = 10;
    private static Transform[,] grid = new Transform[width, height];

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            transform.position += new Vector3(-1, 0, 0);
            if (!ValidMove())
            {
                transform.position -= new Vector3(-1, 0, 0);
            }

        } else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            transform.position += new Vector3(1, 0, 0);
            if (!ValidMove())
            {
                transform.position -= new Vector3(1, 0, 0);
            }
        } else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            transform.RotateAround(
                transform.TransformPoint(rotationPoint),
                new Vector3(0, 0, 1),
                90);
            if (!ValidMove())
            {
                transform.RotateAround(
                    transform.TransformPoint(rotationPoint),
                    new Vector3(0, 0, 1),
                    -90);
            }
        }

        if (Time.time - previousTime > (Input.GetKey(KeyCode.DownArrow)? 
                                            fallTime / 10: 
                                            fallTime))
        {
            transform.position += new Vector3(0, -1, 0);
            if (!ValidMove())
            {
                transform.position -= new Vector3(0, -1, 0);
                AddToGrid();
                CheckForLines();
                this.enabled = false;
                FindAnyObjectByType<Spawner>().NewTetromino();
            }

            previousTime = Time.time;
        }
    }

    private void CheckForLines()
    {
        for (int i=height-1; i>=0; i--)
        {
            if (HasLine(i))
            {
                DeleteLine(i);
                RowDown(i);
                i++; // Re-check this row (blocks above fell down)
            }
        }
    }

    bool HasLine(int i)
    {
        for(int j=0; j<width; j++)
        {
            if(grid[j,i] == null)
            {
                return false;
            }
        }
        return true;
    }   

    void DeleteLine(int i)
    {
        for(int j=0; j<width; j++)
        {
            Destroy(grid[j,i].gameObject);
            grid[j,i] = null;
        }
    }

    void RowDown(int clearedRow)
    {
        // Shift all rows ABOVE the cleared line down by 1
        for (int y = clearedRow; y < height - 1; y++)
        {
            for (int x = 0; x < width; x++)
            {
                grid[x, y] = grid[x, y + 1];

                if (grid[x, y] != null)
                {
                    grid[x, y].transform.position -= new Vector3(0, 1, 0);
                }
            }
        }

        // Clear the very top row
        for (int x = 0; x < width; x++)
        {
            grid[x, height - 1] = null;
        }
    }

    public bool ValidMove()
    {
        foreach (Transform children in transform)
        {
            int roundedX = Mathf.RoundToInt(children.transform.position.x);
            int roundedY = Mathf.RoundToInt(children.transform.position.y);

            if (roundedX < 0 || roundedX >= width || roundedY < 0 || roundedY >= height)
            {
                return false;
            }

            if (grid[roundedX,roundedY] != null) return false;
        }
        return true;
    }

    void AddToGrid()
    {
        foreach (Transform child in transform)
        {
            int roundedX = Mathf.RoundToInt(child.transform.position.x);
            int roundedY = Mathf.RoundToInt(child.transform.position.y);

            grid[roundedX,roundedY] = child;            
        }
    }
}
