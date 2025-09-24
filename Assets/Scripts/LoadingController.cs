using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
public class LoadingController : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(waitForLoading(1f));
    }

    IEnumerator waitForLoading(float time)
    {
        yield return new WaitForSeconds(time);
        ShowMainScene();
    }

    void ShowMainScene()
    {
        SceneManager.LoadScene("SampleScene");
    }

}
