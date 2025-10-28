using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
public class LoadingController : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(WaitForLoading(1f));
    }

    IEnumerator WaitForLoading(float time)
    {
        yield return new WaitForSeconds(time);
        ShowMainScene();
    }

    private void ShowMainScene()
    {
        SceneManager.LoadScene("MainMenuScene");
    }
}
