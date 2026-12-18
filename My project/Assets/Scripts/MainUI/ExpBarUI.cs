using UnityEngine;
using UnityEngine.UI;

public class ExpBarUI : MonoBehaviour
{
    [SerializeField]private Slider slider;

    void Start()
    {
        slider.maxValue = PlayerData.NextLevelExp();
        slider.value = PlayerData.Exp;
    }

    void OnEnable()
    {
        PlayerData.OnExpChanged += OnChanged;
    }

    void OnDisable()
    {
        PlayerData.OnExpChanged -= OnChanged;
    }   

    void OnChanged(int exp,int maxExp)
    {
        slider.maxValue = maxExp;
        slider.value = exp;
    }
}
