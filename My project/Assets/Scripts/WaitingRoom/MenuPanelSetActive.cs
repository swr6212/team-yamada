using UnityEngine;
using UnityEngine.InputSystem;

public class MenuPanelSetActive : MonoBehaviour
{
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private PlayerMove player;

    public void OnClick()
    {
       ToggleMenuPanel();
    }

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
           ToggleMenuPanel();
        } 
    }

    void ToggleMenuPanel()
    {
        menuPanel.SetActive(!menuPanel.activeSelf);
        player.SetMove(!menuPanel.activeSelf);
    }
}
