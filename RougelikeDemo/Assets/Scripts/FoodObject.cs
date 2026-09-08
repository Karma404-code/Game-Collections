using UnityEngine;

public class FoodObject : CellObject
{
    public int foodAmount = 5;

    public override void PlayerEntered()
    {
        GameManager.Instance.ChangeFoodAmount(foodAmount);
        Destroy(gameObject);
    }
}
