using UnityEngine;
using UnityEngine.SceneManagement;

public class BottomPanelController : MonoBehaviour
{
    public void ShowMainScene()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
