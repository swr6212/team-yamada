using UnityEngine;
using UnityEngine.UI;

public class HPBarUI : MonoBehaviour
{
    [SerializeField] private Slider slider;

    void OnEnable()
    {
        PlayerHealth.OnHpChanged += OnChanged;
    }

    void OnDisable()
    {
        PlayerHealth.OnHpChanged -=OnChanged;
    }

    void OnChanged(int  hp,int maxHp)
    {
        slider.maxValue = maxHp;
        slider.value = hp;
    }
}
