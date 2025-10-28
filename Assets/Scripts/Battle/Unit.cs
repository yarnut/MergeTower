using System;
using UnityEngine;
using Zenject;

public class Unit : MonoBehaviour
{
    [SerializeField] private float health;
    [SerializeField] private float HP;
    [SerializeField] private bool isEnemy;
    [SerializeField] private bool isWalking;
    [SerializeField] private IBattleController _battleController;
    public event Action onDestroyed;

    [Inject]
    private void Construct(IBattleController battleController)
    {
        _battleController = battleController;
    }

    private void Awake()
    {
        SetUnitParams();
    }
    public IBattleController GetBattleController() => _battleController;

    public float GetHealth() => health;

    public float GetHP() => HP;

    public bool IsEnemy() => isEnemy;

    public bool IsWalking() => isWalking;

    public void SetUnitParams()
    {
        HP = health;
    }

    public void SetHealth(float unitHealth)
    {
        health = unitHealth;
        SetUnitParams();
    }

    public void ApplyDamage(float damage)
    {
        HP = HP - damage;
        if(HP <= 0)
        {
            DestroyUnit();
        }
    }

    public void DestroyUnit()
    {
        _battleController.GetUnits().Remove(this);
        onDestroyed?.Invoke();
        onDestroyed -= _battleController.CheckBattleEnd;
        Destroy(gameObject);
    }
}
