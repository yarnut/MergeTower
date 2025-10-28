using UnityEngine;
using UnityEngine.UI;

public class BottomMenuButton : MonoBehaviour
{
    [SerializeField] private bool active = false;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Sprite inactiveSprite;

    public void ChangeState(bool isActive)
    {
        active = isActive;
        if (active)
        {
            GetComponent<Image>().sprite = activeSprite;
            GetComponent<Image>().SetNativeSize();
        }
        else
        {
            GetComponent<Image>().sprite = inactiveSprite;
            GetComponent<Image>().SetNativeSize();
        }
    }
}
