
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class WeaponSelectionManager : MonoBehaviour
{
    [Header("Scroll View")]
    [SerializeField] private ScrollRect scrollRect;

    [Header("装備先")]
    [SerializeField] private WeaponDropArea weaponDropArea;

    [Header("選択カラー")]
    [SerializeField] private Color selectedColor = Color.yellow;

    private class WeaponEntry
    {
        public WeaponItemData data;
        public Image image;
        public Color originalColor;
    }

    private readonly List<WeaponEntry> weapons =
        new List<WeaponEntry>();

    private int selectedIndex;

    private void Start()
    {
        RefreshWeaponList();

        if (weapons.Count > 0)
            SelectWeapon(0);
    }

    private void Update()
    {
        if (Keyboard.current == null || weapons.Count == 0)
            return;

        if (Keyboard.current.sKey.wasPressedThisFrame ||
            Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            MoveSelection(1);
        }

        if (Keyboard.current.wKey.wasPressedThisFrame ||
            Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            MoveSelection(-1);
        }

        if (Keyboard.current.enterKey.wasPressedThisFrame ||
            Keyboard.current.numpadEnterKey.wasPressedThisFrame)
        {
            EquipSelectedWeapon();
        }
    }

    public void RefreshWeaponList()
    {
        weapons.Clear();

        if (scrollRect == null || scrollRect.content == null)
        {
            Debug.LogError("Scroll ViewのContentが設定されていません");
            return;
        }

        // 所持武器IDを取得
        List<WandData> ownedWeapons =
            WeaponsManager.AllGetWeapon();

        HashSet<int> ownedWeaponIDs = new HashSet<int>();

        if (ownedWeapons != null)
        {
            foreach (WandData wand in ownedWeapons)
            {
                if (wand != null)
                    ownedWeaponIDs.Add(wand.whichWand);
            }
        }

        foreach (Transform child in scrollRect.content)
        {
            WeaponItemData data =
                child.GetComponent<WeaponItemData>();

            Image image = child.GetComponent<Image>();

            if (data == null || image == null)
                continue;

            // 所持していない武器は非表示
            bool isOwned =
                ownedWeaponIDs.Contains(data.weaponID);

            child.gameObject.SetActive(isOwned && image.enabled);

            if (!isOwned || !image.enabled)
                continue;

            weapons.Add(new WeaponEntry
            {
                data = data,
                image = image,
                originalColor = image.color
            });
        }

        Debug.Log("所持している選択可能な武器数：" + weapons.Count);

        if (weapons.Count == 0)
        {
            selectedIndex = 0;
            return;
        }

        selectedIndex = Mathf.Clamp(
            selectedIndex, 0, weapons.Count - 1);
    }

    private void MoveSelection(int direction)
    {
        int nextIndex = selectedIndex + direction;

        if (nextIndex < 0 || nextIndex >= weapons.Count)
            return;

        SelectWeapon(nextIndex);
    }

    private void SelectWeapon(int index)
    {
        if (index < 0 || index >= weapons.Count)
            return;

        selectedIndex = index;

        for (int i = 0; i < weapons.Count; i++)
        {
            weapons[i].image.color =
                i == selectedIndex
                ? selectedColor
                : weapons[i].originalColor;
        }

        ScrollToSelectedWeapon();

        Debug.Log("選択中：" +
            weapons[selectedIndex].data.weaponName);
    }

    private void EquipSelectedWeapon()
    {
        if (weaponDropArea == null)
        {
            Debug.LogError("WeaponDropAreaが設定されていません");
            return;
        }

        if (weapons.Count == 0)
            return;

        WeaponItemData selectedWeapon =
            weapons[selectedIndex].data;

        weaponDropArea.EquipWeapon(selectedWeapon);

        // 装備成功時に画像が非表示になった場合は一覧を更新
        if (!weapons[selectedIndex].image.enabled)
        {
            RefreshWeaponList();

            if (weapons.Count > 0)
                SelectWeapon(
                    Mathf.Clamp(selectedIndex, 0, weapons.Count - 1));
        }
    }

    private void ScrollToSelectedWeapon()
    {
        if (scrollRect == null ||
            scrollRect.viewport == null ||
            scrollRect.content == null)
            return;

        RectTransform content = scrollRect.content;
        RectTransform viewport = scrollRect.viewport;

        RectTransform selectedRect =
            weapons[selectedIndex].image.rectTransform;

        Canvas.ForceUpdateCanvases();

        Vector3[] corners = new Vector3[4];
        selectedRect.GetWorldCorners(corners);

        float itemBottom =
            viewport.InverseTransformPoint(corners[0]).y;

        float itemTop =
            viewport.InverseTransformPoint(corners[1]).y;

        float viewportTop = viewport.rect.yMax;
        float viewportBottom = viewport.rect.yMin;

        float deltaY = 0f;

        if (itemTop > viewportTop)
            deltaY = viewportTop - itemTop;
        else if (itemBottom < viewportBottom)
            deltaY = viewportBottom - itemBottom;

        if (Mathf.Approximately(deltaY, 0f))
            return;

        Vector3 worldDelta =
            viewport.TransformVector(
                new Vector3(0f, deltaY, 0f));

        Vector3 localDelta =
            content.parent.InverseTransformVector(worldDelta);

        content.anchoredPosition +=
            new Vector2(0f, localDelta.y);

        scrollRect.StopMovement();
    }
}
