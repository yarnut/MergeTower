using System;

public interface IObstaclesController
{
    public event Action OnSwitchToConstruct;
    public event Action<float> OnSoftSpent;
    public event Action<float> OnHardSpent;
    public void SetSoftAmount(float amount);

    public float GetSoftAmount();

    public void SetHardAmount(float amount);

    public float GetHardAmount();

    public void ProcessTheSale(bool forGold, Obstacle obstacle, float price);

    public void SwitchToBattle();

    public void SwitchToConstruct();

    public void GenerateObstacles();
}
