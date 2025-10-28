using UnityEngine;
using System.Collections;
public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 10;

    public void SetSpeed(float bulletSpeed)
    {
        speed = bulletSpeed;
    }

    public void MoveToTarget(Unit target, float damage)
    {
        StartCoroutine(MoveCoroutine(target, damage));
    }

    IEnumerator MoveCoroutine(Unit target, float damage)
    {
        Vector2 startPos = transform.position;
        Vector2 destinationPos = target.transform.position;
        float currentTime = 0;
        float totalTime = Vector2.Distance(startPos, destinationPos) / speed;

        while (currentTime < totalTime)
        {
            currentTime += Time.deltaTime;
            Vector2 pos = Vector2.Lerp(startPos, destinationPos, currentTime / totalTime);
            transform.position = pos;
            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, -.5f);

            yield return null;
        }
        try
        {
            target.ApplyDamage(damage);
        }
        catch
        {
            print("already destroyed");
        }
        Destroy(gameObject);
    }
}
