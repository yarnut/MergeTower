using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class BattleScreenUI : MonoBehaviour, IBattleScreenUI
{
    [SerializeField] private Text _XPText;
    [SerializeField] private RectTransform xpBar;

    public void moveXpBar(float part, float total)
    {
        float percent = part / total;
        xpBar.anchoredPosition = new Vector2(xpBar.sizeDelta.x * percent, 0);
        _XPText.text = part + "/" + total;
    }
}
