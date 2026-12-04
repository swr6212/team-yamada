using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class EquippedWeaponSlot : MonoBehaviour, IPointerClickHandler
{
    private Image weaponImage;
    private Image sourceInventoryImage;
    private Sprite originalSlotSprite;

    [Header("杖のマス目管理")]
    [SerializeField]
    private WandGridManager wandGridManager;

    public int WeaponID { get; private set; }
    public string WeaponName { get; private set; }
    public int MateriaSlotCount { get; private set; }
    public Sprite WeaponSprite { get; private set; }
    public bool HasWeapon { get; private set; }

    private void Awake()
    {
        weaponImage = GetComponent<Image>();

        if (weaponImage != null)
        {
            originalSlotSprite = weaponImage.sprite;
        }
        else
        {
            Debug.LogError("装備枠にImageがありません！");
        }

        if (wandGridManager == null)
        {
            wandGridManager =
                FindFirstObjectByType<WandGridManager>();
        }
    }

    public void SetWeapon(
        int weaponID,
        string weaponName,
        int materiaSlotCount,
        Sprite weaponSprite,
        Image originalImage)
    {
        if (weaponImage == null)
            weaponImage = GetComponent<Image>();

        if (weaponImage == null || weaponSprite == null)
        {
            Debug.LogError("装備画像を設定できません。");
            return;
        }

        WeaponID = weaponID;
        WeaponName = weaponName;
        MateriaSlotCount = Mathf.Max(0, materiaSlotCount);
        WeaponSprite = weaponSprite;
        HasWeapon = true;

        sourceInventoryImage = originalImage;

        weaponImage.sprite = weaponSprite;
        weaponImage.color = Color.white;
        weaponImage.preserveAspect = true;
        weaponImage.enabled = true;

        if (sourceInventoryImage != null)
        {
            sourceInventoryImage.enabled = false;
        }

        Debug.Log("装備画像を設定しました：" + weaponName);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!HasWeapon)
            return;

        MateriaSlotManager manager =
            FindFirstObjectByType<MateriaSlotManager>();

        // 装備中のマテリアを在庫に戻す
        if (manager != null)
        {
            manager.UnequipWand(WeaponID);
        }

        ClearWeapon();

        Debug.Log("武器を外しました！");
    }

    public void ClearWeapon()
    {
        // 武器一覧の画像を再表示
        if (sourceInventoryImage != null)
        {
            sourceInventoryImage.enabled = true;
        }

        // 装備枠の画像を元に戻す
        if (weaponImage != null)
        {
            weaponImage.sprite = originalSlotSprite;
            weaponImage.color = Color.white;
            weaponImage.enabled = true;
        }

        sourceInventoryImage = null;

        WeaponID = 0;
        WeaponName = "";
        WeaponSprite = null;
        MateriaSlotCount = 0;
        HasWeapon = false;

        // 杖のマス目を非表示にする
        if (wandGridManager == null)
        {
            wandGridManager =
                FindFirstObjectByType<WandGridManager>();
        }

        if (wandGridManager != null)
        {
            wandGridManager.HideGrid();
        }

        Debug.Log("武器と杖のマス目を解除しました。");
    }
}