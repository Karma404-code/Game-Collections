using UnityEngine;

public class EnemyObject : CellObject
{
    int health = 10;
    int damage = 2;

    public override void Init(Vector2Int pos)
    {
        base.Init(pos);
        GameManager.Instance.turnManager.OnTick += MoveTowardPlayer;
        GameManager.Instance.turnManager.OnTick += DamagePlayer;
    }

    public override bool PlayerCanEnter()
    {
        health -= damage;
        if (health <= 0)
        {
            KillEnemy();
            return true;
        }
        return false;
    }

    public void MoveTowardPlayer()
    {
        Vector3 playerPos = GameManager.Instance.player.transform.position;
        if (transform.position.x - 1 < playerPos.x )
        {
            transform.position += Vector3.right;
        } else if (transform.position.x + 1 > playerPos.x)
        {
            transform.position += Vector3.left;
        }

        if (transform.position.y - 1 < playerPos.y)
        {
            transform.position += Vector3.up;
        } else if (transform.position.y + 1 > playerPos.y)
        {
            transform.position += Vector3.down;
        }
    }

    public void DamagePlayer()
    {
        Vector3 playerPos = GameManager.Instance.player.transform.position;
        if (Mathf.Abs(transform.position.x - playerPos.x) == 1 || Mathf.Abs(transform.position.y - playerPos.y) == 1)
        {
            GameManager.Instance.ChangeFoodAmount(-3);

        }
    }

    void KillEnemy()
    {
        GameManager.Instance.turnManager.OnTick -= MoveTowardPlayer;
        GameManager.Instance.turnManager.OnTick -= DamagePlayer;

        Destroy(gameObject);
    }

}
