using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BattleModeSwitcher : MonoBehaviour
{
    [SerializeField] private Transform _map;
    [SerializeField] private Text timerText;
    private int seconds = 0;
    
    public void SwitchToBattleMode()
    {
        StartCoroutine(MoveMap(true));
        seconds = 5;
        timerText.text = seconds.ToString();
        StartCoroutine(Delay());
    }

    IEnumerator MoveMap(bool toBattle)
    {
        float movementTime = 0.5f;
        float currentTime = 0;
        Vector3 currentPos = _map.localPosition;
        Vector3 targetPos = new Vector3(0, 0, .05f);
        if (toBattle)
        {
            targetPos = new Vector3(0, -2.5f, 0.05f);
        }
        while(currentTime < movementTime)
        {
            currentTime += Time.deltaTime;
            _map.localPosition = Vector3.Lerp(currentPos, targetPos, currentTime / movementTime);
            yield return null;
        }
    }

    IEnumerator Delay()
    {
        yield return new WaitForSeconds(1f);
        seconds--;
        timerText.text = seconds.ToString();
        if(seconds <= 0)
        {
            SwitchToConstruct();
        }
        else
        {
            StartCoroutine(Delay());
        }
    }

    private void SwitchToConstruct()
    {
        StartCoroutine(MoveMap(false));
    }
}
