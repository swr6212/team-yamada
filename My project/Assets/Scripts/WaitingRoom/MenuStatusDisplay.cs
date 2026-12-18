using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MenuStatusDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text attackText;
    [SerializeField] private TMP_Text attackSpeedText;
    [SerializeField] private Slider hpSlider;
    [SerializeField] private Slider expSlider;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text expText;

    void OnEnable()
    {
        levelText.text = "Level: " + PlayerData.Level;
        attackText.text = "Attack: " + PlayerData.NowAttack();
        attackSpeedText.text = "Attack Speed: " + PlayerData.FireInterval;
        hpSlider.maxValue = PlayerData.MaxHp();
        hpSlider.value = PlayerData.NowHp();
        expSlider.maxValue = PlayerData.NextLevelExp();
        expSlider.value = PlayerData.Exp;
        hpText.text = "HP: " + PlayerData.NowHp() + "/" + PlayerData.MaxHp();
        expText.text = "EXP: " + PlayerData.Exp + "/" + PlayerData.NextLevelExp();
    }
}
