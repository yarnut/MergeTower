using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class TopPanelController : MonoBehaviour
{
    [SerializeField] private List<Image> backs;
    [SerializeField] private Sprite darkSprite;
    [SerializeField] private Sprite lightSprite;
    [SerializeField] private BottomMenuController bottomMenuController;

    private void Awake()
    {
        bottomMenuController.switchedToDark += SwitchToLight;
        bottomMenuController.switchedToLight += SwitchToDark;
    }

    private void SwitchToDark()
    {
        foreach(Image back in backs)
        {
            back.sprite = darkSprite;
        }
    }

    private void SwitchToLight()
    {
        foreach (Image back in backs)
        {
            back.sprite = lightSprite;
        }
    }
}
