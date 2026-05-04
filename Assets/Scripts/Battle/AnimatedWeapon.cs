using UnityEngine;
using System.Collections;
public class AnimatedWeapon : MonoBehaviour
{
    [SerializeField] private float totalAnimationTime = .8f;
    [SerializeField] private float tiltDelta = 7.5f;

    public void Start()
    {
        StartCoroutine(Tilt(tiltDelta));
    }

    IEnumerator Tilt(float zRotation)
    {
        float currentTime = 0;
        float totalTime = totalAnimationTime / 2.5f;
        Vector3 startRotation = transform.localEulerAngles;
        if (startRotation.z > 300)
        {
            startRotation = new Vector3(0, 0, startRotation.z - 360);
        }
        Vector3 targetRotation = new Vector3(0, 0, zRotation);

        while (currentTime < totalTime)
        {
            currentTime += Time.deltaTime;

            Vector3 newRot = Vector3.Lerp(startRotation, targetRotation, currentTime / totalTime);
            print("rotation = " + newRot);
            transform.localEulerAngles = newRot;

            yield return null;
        }
        if (zRotation == tiltDelta)
        {
            StartCoroutine(Tilt(-tiltDelta));
        }
        else
        {
            StartCoroutine(Tilt(tiltDelta));
        }
    }
}
