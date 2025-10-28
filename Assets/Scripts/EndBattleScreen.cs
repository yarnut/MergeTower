using UnityEngine;
using UnityEngine.UI;
using Zenject;
using UnityEngine.SceneManagement;

public class EndBattleScreen : MonoBehaviour
{
    [SerializeField] private Text resultText;
    [SerializeField] private Text softRewardText;
    [SerializeField] private Text hardRewardText;
    [SerializeField] private Image banner;
    [SerializeField] private Sprite defeatSprite;
    [SerializeField] private Sprite winSprite;
    private float softVal;
    private float hardVal;
    private IPlayer _player;

    [Inject]


    private void Construct(IPlayer player)
    {
        _player = player;
    }

    public void SetUpWindow(bool defeated, float soft, float hard)
    {
        if (defeated)
        {
            banner.sprite = defeatSprite;
            resultText.text = "DEFEAT";
        }
        else
        {
            banner.sprite = winSprite;
            resultText.text = "VICTORY";
        }
        softRewardText.text = soft.ToString();
        hardRewardText.text = hard.ToString();
        softVal = soft;
        hardVal = hard;
    }

    public void ClaimReward()
    {
        _player.ChangeGemsAmount(hardVal);
        _player.ChangeGoldAmount(softVal);
        SceneManager.LoadScene("MainMenuScene");
    }
}
