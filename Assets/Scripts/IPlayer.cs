using System;

public interface IPlayer
{
    public float GetXP();

    public float GetGoldAmount();

    public float GetGemsAmount();

    public float GetNextLevelXP();

    public void IncreaseXPBy(float deltaXP);

    public event Action<float, float> OnXPChanged;

    public void ChangeGoldAmount(float delta);

    public void ChangeGemsAmount(float delta);

    public int GetLevel();

    public void increaseLevel();

    public void SetChoosedLevel(int levNum);

    public int GetChoosedLevel();
}
