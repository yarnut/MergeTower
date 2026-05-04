using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Zenject;

public class LevelPanelController : MonoBehaviour
{
    [SerializeField] private GameObject levelButton;
    [SerializeField] List<LevelButton> levelButtons;
    private DiContainer _container;
    private IPlayer _player;

    [Inject]

    private void Construct(DiContainer diContainer, IPlayer player)
    {
        _container = diContainer;
        _player = player;
    }

    private void Start()
    {
        CreateLevelButtons();
    }

    private void CreateLevelButtons()
    {
        levelButtons = new List<LevelButton>();
        levelButtons.Add(levelButton.GetComponent<LevelButton>());
        levelButton.GetComponent<LevelButton>().buttonClicked += SelectButton;
        bool left = true;
        for(int i = 0; i < 5; i++)
        {
            GameObject levButton = _container.InstantiatePrefab(levelButton, levelButton.transform.position, Quaternion.identity, levelButton.transform.parent);
            levButton.transform.SetParent(levelButton.transform.parent, true);
            levButton.transform.localScale = levelButton.transform.localScale;
            if (left)
            {
                levButton.GetComponent<RectTransform>().anchoredPosition = levButton.GetComponent<RectTransform>().anchoredPosition + new Vector2(-levelButton.GetComponent<RectTransform>().sizeDelta.x * 1.5f, levelButton.GetComponent<RectTransform>().sizeDelta.y * 1.5f * (i + 1));
                left = false;
            }
            else
            {
                levButton.GetComponent<RectTransform>().anchoredPosition = levButton.GetComponent<RectTransform>().anchoredPosition + new Vector2(levelButton.GetComponent<RectTransform>().sizeDelta.x * 1.5f, levelButton.GetComponent<RectTransform>().sizeDelta.y * 1.5f * (i + 1));
                left = true;
            }
            levButton.GetComponent<LevelButton>().SetLevel(i + 2);
            levelButtons.Add(levButton.GetComponent<LevelButton>());
            levButton.GetComponent<LevelButton>().buttonClicked += SelectButton;
        }
    }

    private void SelectButton(int levNum)
    {
        foreach(LevelButton b in levelButtons)
        {
            if (b.GetLevel() == levNum)
            {
                b.GetComponent<Image>().color = Color.red;
            }
            else
            {
                b.GetComponent<Image>().color = Color.white;
            }
        }
    }
}
