using System.Collections;
using UnityEngine;
using Zenject;
using static UnityEngine.Rendering.DebugUI;

public class Attacker : Unit
{
    [SerializeField] private float damage;
    [SerializeField] private float range;
    [SerializeField] private float attackSpeed;
    [SerializeField] private Unit target;
    [SerializeField] private bool hasTarget = false;
    [SerializeField] private GameObject bulletPrefab;


    public bool GetHasTarget() => hasTarget;

    private void Start()
    {
        StartCoroutine(AttackCoroutine());
    }

    public void LoseTarget()
    {
        hasTarget = false;
        target.onDestroyed -= LoseTarget;

    }

    public void Aim()
    {
        if (!hasTarget)
        {
            hasTarget = false;
            float distance = range;
            foreach (Unit unit in GetBattleController().GetUnits())
            {
                if (IsEnemy() != unit.IsEnemy())
                {
                    if (Vector2.Distance(transform.position, unit.transform.position) <= distance)
                    {
                        distance = Vector2.Distance(transform.position, unit.transform.position);
                        target = unit;
                        hasTarget = true;
                    }
                }
            }
            if (hasTarget)
            {
                target.onDestroyed += LoseTarget;
            }
        }
    }

    public void Attack()
    {
        if (hasTarget)
        {
            Shoot(target, damage);
        }
        else
        {
            Aim();
        }
        StartCoroutine(AttackCoroutine());
    }

    private void Shoot(Unit target, float damage)
    {
        GameObject bullet = Instantiate(bulletPrefab, Vector3.zero, Quaternion.identity);
        bullet.transform.SetParent(transform.parent);
        bullet.transform.localScale = bulletPrefab.transform.localScale;
        bullet.transform.localPosition = transform.localPosition;
        bullet.GetComponent<Bullet>().MoveToTarget(target, damage);
    }

    IEnumerator AttackCoroutine()
    {
        yield return new WaitForSeconds(attackSpeed);
        Attack();
    }
}
