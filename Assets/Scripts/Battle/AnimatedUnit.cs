using System.Collections;
using UnityEngine;

public class AnimatedUnit : MonoBehaviour
{
    [SerializeField] private float totalAnimationTime = 1f;
    [SerializeField] private float tiltDelta = 5f;
    [SerializeField] private float verticalDelta = .1f;
    [SerializeField] private float normalYPos;

    public void Start()
    {
        normalYPos = transform.localPosition.y;
        StartCoroutine(Tilt(tiltDelta));
        StartCoroutine(MoveVertical(verticalDelta));
    }

    IEnumerator Tilt(float zRotation)
    {
        float currentTime = 0;
        float totalTime = totalAnimationTime / 2.5f;
        Vector3 startRotation = transform.localEulerAngles;
        if(startRotation.z > 300)
        {
            startRotation = new Vector3(0, 0, startRotation.z - 360);
        }
        Vector3 targetRotation = new Vector3(0, 0, zRotation);

        while(currentTime < totalTime)
        {
            currentTime += Time.deltaTime;

            Vector3 newRot = Vector3.Lerp(startRotation, targetRotation, currentTime / totalTime);
            print("rotation = " + newRot);
            transform.localEulerAngles = newRot;

            yield return null;
        }
        if(zRotation == tiltDelta)
        {
            StartCoroutine(Tilt(-tiltDelta));
        }
        else
        {
            StartCoroutine(Tilt(tiltDelta));
        }
    }

    IEnumerator MoveVertical(float yPos)
    {
        float currentTime = 0;
        float totalTime = totalAnimationTime / 2f;
        Vector3 startPos = transform.localPosition;
        Vector3 targetPos = new Vector3(transform.localPosition.x, normalYPos + yPos, transform.localPosition.z);

        while (currentTime < totalTime)
        {
            currentTime += Time.deltaTime;

            transform.localPosition = Vector3.Lerp(startPos, targetPos, currentTime / totalTime);

            yield return null;
        }
        if (yPos == verticalDelta)
        {
            StartCoroutine(MoveVertical(0));
        }
        else
        {
            StartCoroutine(MoveVertical(verticalDelta));
        }
    }
}
