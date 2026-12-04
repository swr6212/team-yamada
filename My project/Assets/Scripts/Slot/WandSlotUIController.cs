
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class WandSlotUIController : MonoBehaviour
{
    [Header("UI設定")]
    [SerializeField] private Transform slotParent;
    [SerializeField] private Button slotButtonPrefab;

    // 現在選択している杖
    private WandData selectedWand;

    // 生成したスロットUI
    private List<Button> generatedSlots = new List<Button>();

    // 杖を選択
    public void SelectWand(int wandID)
    {
        List<WandData> weapons = WeaponsManager.AllGetWeapon();

        selectedWand = weapons.Find(w => w.whichWand == wandID);

        if (selectedWand == null)
        {
            Debug.LogWarning("所持している杖が見つかりません ID：" + wandID);
            ClearSlots();
            return;
        }

        UpdateSlotUI();
    }

    // スロットUI更新
    public void UpdateSlotUI()
    {
        ClearSlots();

        if (selectedWand == null)
        {
            return;
        }

        // CSVからスロット数を取得
        int maxSlot = BukiCSVManager.GetSlotCount(selectedWand.whichWand);

        if (maxSlot <= 0)
        {
            Debug.LogWarning("スロット数が取得できません");
            return;
        }

        if (selectedWand.wordsID == null)
        {
            selectedWand.wordsID = new List<int>();
        }

        // スロット数分だけUIを生成
        for (int i = 0; i < maxSlot; i++)
        {
            Button slotButton = Instantiate(slotButtonPrefab, slotParent);

            generatedSlots.Add(slotButton);

            TMP_Text slotText =
                slotButton.GetComponentInChildren<TMP_Text>(true);

            if (i < selectedWand.wordsID.Count)
            {
                // 文字が装着されている場合
                int wordID = selectedWand.wordsID[i];

                if (slotText != null)
                {
                    slotText.text = "文字 ID : " + wordID;
                }

                // クリックすると文字を取り外す
                slotButton.onClick.RemoveAllListeners();

                int removeID = wordID;

                slotButton.onClick.AddListener(() =>
                {
                    RemoveWord(removeID);
                });
            }
            else
            {
                // 空きスロットの場合
                if (slotText != null)
                {
                    slotText.text = "空き";
                }

                slotButton.onClick.RemoveAllListeners();
            }
        }

        Debug.Log("杖ID：" + selectedWand.whichWand +
                  " スロット数：" + maxSlot);
    }

    // 文字を装着
    public bool EquipWord(int wordID)
    {
        if (selectedWand == null)
        {
            Debug.LogWarning("杖が選択されていません");
            return false;
        }

        if (wordID < 1)
        {
            Debug.LogWarning("無効な文字IDです");
            return false;
        }

        int maxSlot =
            BukiCSVManager.GetSlotCount(selectedWand.whichWand);

        if (selectedWand.wordsID == null)
        {
            selectedWand.wordsID = new List<int>();
        }

        // ① スロット数を確認
        if (selectedWand.wordsID.Count >= maxSlot)
        {
            Debug.Log("スロットに空きがありません");
            return false;
        }

        // ② 在庫を消費
        if (!WordsManager.UseWords(wordID))
        {
            Debug.Log("文字の在庫がありません ID：" + wordID);
            return false;
        }

        // ③ 成功した場合だけ装着
        selectedWand.wordsID.Add(wordID);

        UpdateSlotUI();

        Debug.Log("文字を装着しました ID：" + wordID);

        return true;
    }

    // 文字を取り外す
    public void RemoveWord(int wordID)
    {
        if (selectedWand == null)
        {
            return;
        }

        // ① 杖から文字を取り外す
        if (!selectedWand.wordsID.Remove(wordID))
        {
            return;
        }

        // ② 在庫に戻す
        WordsManager.AddWords(wordID, 1);

        UpdateSlotUI();

        Debug.Log("文字を取り外しました ID：" + wordID);
    }

    // スロットUIを削除
    private void ClearSlots()
    {
        foreach (Button slot in generatedSlots)
        {
            if (slot != null)
            {
                Destroy(slot.gameObject);
            }
        }

        generatedSlots.Clear();
    }
}
