
using UnityEngine;

public class WeaponDrag : MonoBehaviour
{
    [Header("武器設定")]
    public string weaponName = "武器";

    [Min(1)]
    public int weaponID = 1;

    // CSVから取得するため、基本的に使用しない
    public int materiaSlotCount = 3;
}
