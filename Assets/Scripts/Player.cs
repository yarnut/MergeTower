using System;
using UnityEngine;

public class Player : MonoBehaviour, IPlayer
{
    [SerializeField] private float XP;
    [SerializeField] private float nextLevelXP;
    public event Action<float, float> OnXPChanged;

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

}
