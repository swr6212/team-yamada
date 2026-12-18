
using UnityEngine;
using UnityEngine.UI;

public class WeaponDropArea : MonoBehaviour
{
    [Header("ƒ}ƒeƒŠƒAŠÇ—")]
    [SerializeField] private MateriaSlotManager materiaSlotManager;

    [Header("ñ‚Ìƒ}ƒX–ÚŠÇ—")]
    [SerializeField] private WandGridManager wandGridManager;

    private Image targetImage;

    private void Awake()
    {
        targetImage = GetComponent<Image>();

        if (materiaSlotManager == null)
            materiaSlotManager = FindFirstObjectByType<MateriaSlotManager>();

        if (wandGridManager == null)
            wandGridManager = FindFirstObjectByType<WandGridManager>();
    }

    public void EquipWeapon(WeaponItemData weapon)
    {
        if (weapon == null)
            return;

        Image sourceImage = weapon.GetComponent<Image>();

        if (sourceImage == null || sourceImage.sprite == null)
        {
            Debug.LogWarning("•Ší‰æ‘œ‚Ü‚½‚ÍSprite‚ª‚ ‚è‚Ü‚¹‚ñ");
            return;
        }

        if (targetImage == null)
            targetImage = GetComponent<Image>();

        if (targetImage == null)
        {
            Debug.LogError("‘•”õæ‚ÌImage‚ª‚ ‚è‚Ü‚¹‚ñ");
            return;
        }

        if (materiaSlotManager == null)
            materiaSlotManager = FindFirstObjectByType<MateriaSlotManager>();

        if (materiaSlotManager == null)
        {
            Debug.LogError("MateriaSlotManager‚ªŒ©‚Â‚©‚è‚Ü‚¹‚ñ");
            return;
        }

        int slotCount = BukiCSVManager.GetSlotCount(weapon.weaponID);

        if (slotCount <= 0)
        {
            Debug.LogError("CSV‚©‚çƒXƒƒbƒg”‚ğæ“¾‚Å‚«‚Ü‚¹‚ñ");
            return;
        }

        EquippedWeaponSlot slot =
            targetImage.GetComponent<EquippedWeaponSlot>();

        if (slot == null)
            slot = targetImage.gameObject.AddComponent<EquippedWeaponSlot>();

        // ‡@ •Ší‚ğŠƒŠƒXƒg‚É“o˜^
        WeaponsManager.AddWeapon(weapon.weaponID);

        // ‡A “o˜^‚µ‚½•Ší‚ğ‘I‘ğ
        if (!materiaSlotManager.SelectWand(weapon.weaponID))
        {
            Debug.LogError("SelectWand‚É¸”s‚µ‚Ü‚µ‚½");
            return;
        }

        // ‡B Œ»İ‚Ì‘•”õ‚ğ‰ğœ
        if (slot.HasWeapon)
        {
            materiaSlotManager.UnequipWand(slot.WeaponID);
            slot.ClearWeapon();
        }

        // ‡C ‘•”õ‰æ‘œ‚ğİ’è
        slot.SetWeapon(
            weapon.weaponID,
            weapon.weaponName,
            slotCount,
            sourceImage.sprite,
            sourceImage
        );

        if (!slot.HasWeapon)
        {
            Debug.LogError("‘•”õ‰æ‘œ‚Ìİ’è‚É¸”s‚µ‚Ü‚µ‚½");
            return;
        }

        if (wandGridManager == null)
            wandGridManager = FindFirstObjectByType<WandGridManager>();

        if (wandGridManager != null)
            wandGridManager.ShowGrid();

        Debug.Log("•Ší‘•”õ¬Œ÷I IDF" + weapon.weaponID);
    }
}
