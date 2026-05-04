using System;
using UnityEngine;

public class Player : MonoBehaviour, IPlayer
{
    [SerializeField] private float XP;
    [SerializeField] private float nextLevelXP;
    [SerializeField] private float gold = 10;
    [SerializeField] private float gems = 10;
    [SerializeField] private int level = 1;
    [SerializeField] private int choosedLevel;
    public event Action<float, float> OnXPChanged;

    public int GetLevel() => level;

    public void increaseLevel()
    {
        level++;
    }

    public float GetGoldAmount() => gold;

    public float GetGemsAmount() => gems;

    public void ChangeGoldAmount(float delta)
    {
        gold += delta;
    }

    public void ChangeGemsAmount(float delta)
    {
        gems += delta;
    }

    public float GetXP() => XP;

    public float GetNextLevelXP() => nextLevelXP;

    public void Start()
    {
        DontDestroyOnLoad(this);
    }

    public void IncreaseXPBy(float deltaXP)
    {
        XP += deltaXP;
        if(XP > nextLevelXP)
        {
            LevelUp();
        }
        OnXPChanged.Invoke(XP, nextLevelXP);
    }

    private void LevelUp()
    {
        XP = 0;
    }

    public void SetChoosedLevel(int levNum)
    {
        choosedLevel = levNum;
    }

    public int GetChoosedLevel()
    {
        return choosedLevel;
    }
}
