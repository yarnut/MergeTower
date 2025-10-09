using System;

public interface IPlayer
{
    public float GetXP();

    public float GetNextLevelXP();

    public void IncreaseXPBy(float deltaXP);

    public event Action<float, float> OnXPChanged;
}
