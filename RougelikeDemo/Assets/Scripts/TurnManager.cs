using UnityEngine;

public class TurnManager
{
    private int tick;
    public event System.Action OnTick;

    public void TurnManger()
    {
        tick = 1;
    }

    public void Tick()
    {
        tick++;
        OnTick?.Invoke();
    }
}
