using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class WeaponDropArea : MonoBehaviour, IDropHandler
{
    [Header("マテリアスロット管理")]
    [SerializeField]
    private MateriaSlotManager materiaSlotManager;

    [Header("杖のマス目管理")]
    [SerializeField]
    private WandGridManager wandGridManager;

    private Image targetImage;

    private void Awake()
    {
        targetImage = GetComponent<Image>();

        if (targetImage == null)
        {
            Debug.LogError("WeaponDropArea：装備枠にImageがありません！");
        }

        if (materiaSlotManager == null)
        {
            materiaSlotManager = FindFirstObjectByType<MateriaSlotManager>();
        }

        if (wandGridManager == null)
        {
            wandGridManager = FindFirstObjectByType<WandGridManager>();
        }

        if (wandGridManager != null)
        {
            wandGridManager.HideGrid();
        }

        Debug.Log("WeaponDropArea起動");
    }

    public void OnDrop(PointerEventData eventData)
    {
        Debug.Log("WeaponDropArea：OnDrop");

        if (eventData.pointerDrag == null)
            return;

        WeaponDrag weapon =
            eventData.pointerDrag.GetComponent<WeaponDrag>();

        if (weapon == null)
            return;

        Image sourceImage = weapon.GetComponent<Image>();

        if (sourceImage == null || sourceImage.sprite == null)
        {
            Debug.LogWarning("ドラッグ元の画像がありません。");
            return;
        }

        if (weapon.weaponID < 1)
        {
            Debug.LogWarning("武器IDが正しくありません。");
            return;
        }

        if (materiaSlotManager == null)
        {
            materiaSlotManager =
                FindFirstObjectByType<MateriaSlotManager>();
        }

        if (materiaSlotManager == null)
        {
            Debug.LogError("MateriaSlotManagerがありません。");
            return;
        }

        if (wandGridManager == null)
        {
            wandGridManager =
                FindFirstObjectByType<WandGridManager>();
        }

        if (targetImage == null)
        {
            targetImage = GetComponent<Image>();
        }

        if (targetImage == null)
        {
            Debug.LogError("装備枠のImageがありません。");
            return;
        }

        int slotCount =
            BukiCSVManager.GetSlotCount(weapon.weaponID);

        if (slotCount <= 0)
        {
            Debug.LogWarning("武器のスロット数が取得できません。");
            return;
        }

        EquippedWeaponSlot slot =
            targetImage.GetComponent<EquippedWeaponSlot>();

        if (slot == null)
        {
            slot = targetImage.gameObject
                .AddComponent<EquippedWeaponSlot>();
        }

        // 現在装備している杖を解除
        if (slot.HasWeapon)
        {
            materiaSlotManager.UnequipWand(slot.WeaponID);
            slot.ClearWeapon();
        }

        // テスト用：ドラッグした杖をWeaponsManagerに登録
        WeaponsManager.AddWeapon(weapon.weaponID);

        // 登録した杖を選択
        if (!materiaSlotManager.SelectWand(weapon.weaponID))
        {
            Debug.LogError("SelectWandに失敗しました。");
            return;
        }

        // 装備枠に画像を設定
        slot.SetWeapon(
            weapon.weaponID,
            weapon.weaponName,
            slotCount,
            sourceImage.sprite,
            sourceImage
        );

        // 杖のマス目を表示
        if (wandGridManager != null)
        {
            wandGridManager.ShowGrid();
        }

        Debug.Log("武器装備成功！ ID：" + weapon.weaponID);
    }
}