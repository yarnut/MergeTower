using UnityEngine;
using UnityEngine.UI;

public class BottomMenuButton : MonoBehaviour
{
    [SerializeField] private bool active = false;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Sprite inactiveSprite;
    [SerializeField] private RectTransform icon;
    public void ChangeState(bool isActive)
    {
        active = isActive;
        if (active)
        {
            GetComponent<Image>().sprite = activeSprite;
            GetComponent<Image>().SetNativeSize();
            icon.localScale = new Vector3(1.5f, 1.5f, 1);
            icon.anchoredPosition = new Vector3(0, 50, 0);
        }
        else
        {
            GetComponent<Image>().sprite = inactiveSprite;
            GetComponent<Image>().SetNativeSize();
            icon.localScale = Vector3.one;
            icon.anchoredPosition = Vector3.zero;
        }
    }
}
