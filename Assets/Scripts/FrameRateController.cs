using UnityEngine;
using UnityEngine.UI;

public class FrameRateController : MonoBehaviour
{
    [SerializeField] Text targetFrameRateText;
    [SerializeField] Text fpsText;
    public float deltaTime;
    void Start()
    {
        Application.targetFrameRate = 70;
     //   InvokeRepeating("GetFPS", 1, 1);
    }

    private void GetFPS()
    {
        float fps = (int)(1f / Time.unscaledDeltaTime);
        fpsText.text = Mathf.Ceil(fps).ToString();
        targetFrameRateText.text = Application.targetFrameRate.ToString();
    }
}
