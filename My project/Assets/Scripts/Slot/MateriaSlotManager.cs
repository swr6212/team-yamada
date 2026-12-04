
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class MateriaSlotManager : MonoBehaviour
{
    [Header("マテリア装着エリア")]
    [SerializeField] private Transform slotParent;

    [Header("マテリア一覧")]
    [SerializeField] private Transform materiaListParent;

    [Header("スロット設定")]
    [SerializeField] private Vector2 slotSize = new Vector2(70f, 70f);
    [SerializeField] private float slotSpacing = 10f;

    [Header("スロット背景色")]
    [SerializeField]
    private Color slotColor = new Color(0.2f, 0.2f, 0.2f, 0.9f);

    private WandData selectedWand;

    private readonly List<GameObject> slots =
        new List<GameObject>();

    // 杖を選択
    public bool SelectWand(int wandID)
    {
        List<WandData> weapons = WeaponsManager.AllGetWeapon();

        selectedWand =
            weapons.Find(w => w != null && w.whichWand == wandID);

        if (selectedWand == null)
        {
            Debug.LogWarning(
                "所持している杖が見つかりません ID：" + wandID
            );

            ClearSlots();
            return false;
        }

        if (selectedWand.wordsID == null)
        {
            selectedWand.wordsID = new List<int>();
        }

        int slotCount = BukiCSVManager.GetSlotCount(wandID);

        ClearSlots();
        CreateSlots(slotCount);

        Debug.Log(
            "杖を選択しました。ID：" + wandID
            + " スロット数：" + slotCount
        );

        return true;
    }

    // スロット生成
    public void ShowSlots(int slotCount)
    {
        ClearSlots();
        CreateSlots(slotCount);
    }

    private void CreateSlots(int slotCount)
    {
        if (slotParent == null)
        {
            Debug.LogError(
                "MateriaSlotManager：Slot Parentが未設定です。"
            );
            return;
        }

        slotCount = Mathf.Max(0, slotCount);

        for (int i = 0; i < slotCount; i++)
        {
            GameObject slotObject = new GameObject(
                "MateriaSlot" + (i + 1),
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image),
                typeof(MateriaDropSlot)
            );

            slotObject.transform.SetParent(slotParent, false);

            RectTransform rect =
                slotObject.GetComponent<RectTransform>();

            rect.sizeDelta = slotSize;
            rect.anchorMin = new Vector2(0f, 0.5f);
            rect.anchorMax = new Vector2(0f, 0.5f);
            rect.pivot = new Vector2(0f, 0.5f);

            rect.anchoredPosition = new Vector2(
                i * (slotSize.x + slotSpacing),
                0f
            );

            Image background =
                slotObject.GetComponent<Image>();

            background.color = slotColor;
            background.raycastTarget = true;

            GameObject iconObject = new GameObject(
                "MateriaIcon",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image)
            );

            iconObject.transform.SetParent(
                slotObject.transform,
                false
            );

            RectTransform iconRect =
                iconObject.GetComponent<RectTransform>();

            iconRect.anchorMin = Vector2.zero;
            iconRect.anchorMax = Vector2.one;
            iconRect.offsetMin = new Vector2(5f, 5f);
            iconRect.offsetMax = new Vector2(-5f, -5f);

            Image icon = iconObject.GetComponent<Image>();

            icon.preserveAspect = true;
            icon.raycastTarget = false;
            icon.enabled = false;

            MateriaDropSlot dropSlot =
                slotObject.GetComponent<MateriaDropSlot>();

            dropSlot.Initialize(icon, this);

            slots.Add(slotObject);
        }

        RestoreEquippedWords();

        Debug.Log(
            "マテリアスロットを " + slotCount + " 個表示しました。"
        );
    }

    // 保存されている装着文字を復元
    private void RestoreEquippedWords()
    {
        if (selectedWand == null ||
            selectedWand.wordsID == null)
            return;

        int count = Mathf.Min(
            slots.Count,
            selectedWand.wordsID.Count
        );

        for (int i = 0; i < count; i++)
        {
            int wordID = selectedWand.wordsID[i];

            if (wordID < 1)
                continue;

            MateriaDropSlot dropSlot =
                slots[i].GetComponent<MateriaDropSlot>();

            MateriaDrag materia = FindMateriaObject(wordID);

            Sprite sprite = null;

            if (materia != null)
            {
                Image image = materia.GetComponent<Image>();

                if (image != null)
                    sprite = image.sprite;
            }

            dropSlot.SetSavedMateria(wordID, sprite);

            // 装着中の文字は一覧から隠す
            if (materia != null)
            {
                materia.gameObject.SetActive(false);
            }
        }
    }

    // 文字IDから一覧のマテリアを探す
    private MateriaDrag FindMateriaObject(int wordID)
    {
        if (materiaListParent == null)
            return null;

        MateriaDrag[] materiaList =
            materiaListParent.GetComponentsInChildren<MateriaDrag>(true);

        foreach (MateriaDrag materia in materiaList)
        {
            if (materia != null && materia.materiaID == wordID)
                return materia;
        }

        return null;
    }

    // マテリアを装着
    public bool EquipMateria(
        MateriaDropSlot targetSlot,
        MateriaDrag materia)
    {
        if (selectedWand == null)
        {
            Debug.LogWarning("杖が選択されていません。");
            return false;
        }

        if (targetSlot == null || materia == null)
            return false;

        if (targetSlot.HasMateria)
        {
            Debug.Log("このスロットには既に文字が装着されています。");
            return false;
        }

        int wordID = materia.materiaID;

        if (wordID < 1)
        {
            Debug.LogWarning("無効な文字IDです。");
            return false;
        }

        Image sourceImage = materia.GetComponent<Image>();

        if (sourceImage == null || sourceImage.sprite == null)
        {
            Debug.LogWarning("マテリア画像が設定されていません。");
            return false;
        }

        if (selectedWand.wordsID == null)
        {
            selectedWand.wordsID = new List<int>();
        }

        int maxSlot =
            BukiCSVManager.GetSlotCount(selectedWand.whichWand);

        // ① 空きスロットを確認
        if (selectedWand.wordsID.Count >= maxSlot)
        {
            Debug.Log("スロットに空きがありません。");
            return false;
        }

        // ② 在庫を消費
        if (!WordsManager.UseWords(wordID))
        {
            Debug.Log("文字の在庫がありません ID：" + wordID);
            return false;
        }

        // ③ 杖のデータに登録
        selectedWand.wordsID.Add(wordID);

        // ④ UIに装着
        targetSlot.SetEquippedMateria(materia);

        materia.MarkEquipped();

        Debug.Log(
            materia.materiaName
            + " を装着しました。ID：" + wordID
        );

        return true;
    }

    // マテリアを個別に取り外す
    public void RemoveMateria(MateriaDropSlot targetSlot)
    {
        if (selectedWand == null || targetSlot == null)
            return;

        int wordID = targetSlot.EquippedWordID;

        if (wordID < 1)
            return;

        // ① 杖の装着リストから削除
        if (!selectedWand.wordsID.Remove(wordID))
        {
            Debug.LogWarning(
                "杖の装着データが見つかりません ID：" + wordID
            );
            return;
        }

        // ② 在庫に返却
        WordsManager.AddWords(wordID, 1);

        // ③ 一覧のマテリアを復帰
        MateriaDrag materia = targetSlot.EquippedMateria;

        if (materia == null)
        {
            materia = FindMateriaObject(wordID);
        }

        if (materia != null)
        {
            ReturnMateria(materia);
        }
        else
        {
            Debug.LogWarning(
                "一覧に戻すマテリアが見つかりません ID：" + wordID
            );
        }

        // ④ スロットを空にする
        targetSlot.ClearMateria();

        Debug.Log("文字を取り外しました。ID：" + wordID);
    }

    // 杖を装備解除する
    // 装着文字をすべて在庫に返す
    public void UnequipWand(int wandID)
    {
        List<WandData> weapons = WeaponsManager.AllGetWeapon();

        WandData wand =
            weapons.Find(w => w != null && w.whichWand == wandID);

        if (wand == null)
        {
            Debug.LogWarning(
                "装備解除する杖が見つかりません ID：" + wandID
            );
            return;
        }

        if (wand.wordsID == null)
        {
            wand.wordsID = new List<int>();
        }

        // 装着文字をすべて在庫に戻す
        foreach (int wordID in wand.wordsID)
        {
            if (wordID < 1)
                continue;

            WordsManager.AddWords(wordID, 1);

            // 一覧のマテリアを再表示
            MateriaDrag materia = FindMateriaObject(wordID);

            if (materia != null)
            {
                ReturnMateria(materia);
            }
        }

        // 杖の装着データを空にする
        wand.wordsID.Clear();

        Debug.Log(
            "杖 ID：" + wandID
            + " の装着文字をすべて在庫に返しました。"
        );

        // 現在選択中の杖なら枠を消す
        if (selectedWand != null &&
            selectedWand.whichWand == wandID)
        {
            selectedWand = null;
            ClearSlots();
        }
    }

    // 杖切り替え時にUIだけを消す
    // 在庫や装着データは変更しない
    private void ClearSlots()
    {
        foreach (GameObject slotObject in slots)
        {
            if (slotObject != null)
            {
                Destroy(slotObject);
            }
        }

        slots.Clear();
    }

    // マテリアを元の一覧に戻す
    public void ReturnMateria(MateriaDrag materia)
    {
        if (materia == null)
            return;

        materia.ReturnToOriginalPosition();
    }
}


// マテリア装着スロット
public class MateriaDropSlot : MonoBehaviour,
    IDropHandler, IPointerClickHandler
{
    private Image icon;
    private MateriaSlotManager manager;

    private MateriaDrag equippedMateria;
    private int equippedWordID;

    public bool HasMateria
    {
        get { return equippedWordID > 0; }
    }

    public int EquippedWordID
    {
        get { return equippedWordID; }
    }

    public MateriaDrag EquippedMateria
    {
        get { return equippedMateria; }
    }

    public void Initialize(
        Image targetIcon,
        MateriaSlotManager slotManager)
    {
        icon = targetIcon;
        manager = slotManager;
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null)
            return;

        MateriaDrag materia =
            eventData.pointerDrag.GetComponent<MateriaDrag>();

        if (materia == null || icon == null || manager == null)
            return;

        manager.EquipMateria(this, materia);
    }

    // クリックすると文字を取り外す
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!HasMateria || manager == null)
            return;

        manager.RemoveMateria(this);
    }

    // 新しく装着した文字を設定
    public void SetEquippedMateria(MateriaDrag materia)
    {
        if (materia == null)
            return;

        Image sourceImage = materia.GetComponent<Image>();

        if (sourceImage == null || sourceImage.sprite == null)
            return;

        equippedMateria = materia;
        equippedWordID = materia.materiaID;

        icon.sprite = sourceImage.sprite;
        icon.preserveAspect = true;
        icon.enabled = true;
    }

    // 保存済みデータから表示
    public void SetSavedMateria(int wordID, Sprite sprite)
    {
        equippedWordID = wordID;
        equippedMateria = null;

        if (icon != null)
        {
            icon.sprite = sprite;
            icon.enabled = sprite != null;
            icon.preserveAspect = true;
        }
    }

    // スロットを空にする
    public void ClearMateria()
    {
        equippedMateria = null;
        equippedWordID = 0;

        if (icon != null)
        {
            icon.sprite = null;
            icon.enabled = false;
        }
    }
}
