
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

        if (materiaSlotManager == null)
            materiaSlotManager = FindFirstObjectByType<MateriaSlotManager>();

        if (wandGridManager == null)
            wandGridManager = FindFirstObjectByType<WandGridManager>();

        Debug.Log("WeaponDropArea 起動");
    }

    public void OnDrop(PointerEventData eventData)
    {
        Debug.Log("WeaponDropArea：ドロップ検知");

        if (eventData.pointerDrag == null)
        {
            Debug.LogWarning("ドラッグ元がありません");
            return;
        }

        WeaponDrag weapon =
            eventData.pointerDrag.GetComponent<WeaponDrag>();

        if (weapon == null)
        {
            Debug.LogWarning("WeaponDragが見つかりません");
            return;
        }

        Image sourceImage = weapon.GetComponent<Image>();

        if (sourceImage == null || sourceImage.sprite == null)
        {
            Debug.LogWarning("武器画像またはSpriteがありません");
            return;
        }

        if (targetImage == null)
            targetImage = GetComponent<Image>();

        if (targetImage == null)
        {
            Debug.LogError("装備枠にImageがありません");
            return;
        }

        if (materiaSlotManager == null)
            materiaSlotManager = FindFirstObjectByType<MateriaSlotManager>();

        if (materiaSlotManager == null)
        {
            Debug.LogError("MateriaSlotManagerが見つかりません");
            return;
        }

        int slotCount = BukiCSVManager.GetSlotCount(weapon.weaponID);

        Debug.Log("取得した武器スロット数：" + slotCount);

        if (slotCount <= 0)
        {
            Debug.LogError("CSVからスロット数を取得できません");
            return;
        }

        EquippedWeaponSlot slot =
            targetImage.GetComponent<EquippedWeaponSlot>();

        if (slot == null)
            slot = targetImage.gameObject.AddComponent<EquippedWeaponSlot>();

        // 既存装備を解除
        if (slot.HasWeapon)
        {
            materiaSlotManager.UnequipWand(slot.WeaponID);
            slot.ClearWeapon();
        }

        // 現在のテスト用登録処理は維持
        WeaponsManager.AddWeapon(weapon.weaponID);

        if (!materiaSlotManager.SelectWand(weapon.weaponID))
        {
            Debug.LogError("SelectWandに失敗しました。");
            return;
        }

        slot.SetWeapon(
            weapon.weaponID,
            weapon.weaponName,
            slotCount,
            sourceImage.sprite,
            sourceImage
        );

        if (!slot.HasWeapon)
        {
            Debug.LogError("装備画像の設定に失敗しました");
            return;
        }

        if (wandGridManager == null)
            wandGridManager = FindFirstObjectByType<WandGridManager>();

        if (wandGridManager != null)
            wandGridManager.ShowGrid();

        Debug.Log("武器装備成功！ ID：" + weapon.weaponID);
    }
}
