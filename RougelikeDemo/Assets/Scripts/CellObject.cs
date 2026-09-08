using UnityEngine;

public class CellObject : MonoBehaviour
{
    protected Vector2Int cellPos;

    public virtual void Init(Vector2Int pos)
    {
        cellPos = pos;
    }

    public virtual void PlayerEntered()
    {

    }

    public virtual bool PlayerCanEnter()
    {
        return true;
    }
}
