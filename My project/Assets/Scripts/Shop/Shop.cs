using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class Shop : MonoBehaviour
{

    [Header("UIパネルの紐づけ")]
    [SerializeField] private GameObject ShopPanel;
    [SerializeField] private GameObject YesNoPanel;

    [Header("購入確認ウィンドウのテキスト紐づけ")]
    [SerializeField] private Text confirmNameText;
    [SerializeField] private Text confirmPriceText;

    [Header("アイテムランダム配置の設定")]
    [SerializeField] private Transform itemContainer;
    [SerializeField] private int displayCount = 3; // 3種類の間は3、増えたら6に変更

    private ShopItem selectedItem;

    private void Start()
    {
        // ゲーム開始時に、前回保存された重複回数があれば復元してCSVを再読み込みする
        LoadSavedStacks();
    }

    // 保存済みの重複回数を各ShopItemに反映
    private void LoadSavedStacks()
    {
        if (itemContainer == null) return;

        ShopItem[] items = itemContainer.GetComponentsInChildren<ShopItem>(true);
        foreach (ShopItem item in items)
        {
            // 保存されていなければ初期値の 1 を使う
            int savedStack = PlayerPrefs.GetInt($"Item_{item.itemId}_Stack", 1);
            item.stackCount = Mathf.Clamp(savedStack, 1, 15);
            item.LoadDataFromCSV();
        }
    }

    public void OpenShop()
    {
        RandomizeShopItems();
        ShopPanel.SetActive(true);
    }

    public void CloseShop()
    {
        ShopPanel.SetActive(false);
    }

    public void OnClickResetButton()
    {
        RandomizeShopItems();
    }

    private void RandomizeShopItems()
    {
        if (itemContainer == null) return;

        List<Transform> allItems = new List<Transform>();
        for (int i = 0; i < itemContainer.childCount; i++)
        {
            Transform child = itemContainer.GetChild(i);
            child.gameObject.SetActive(false);
            allItems.Add(child);
        }

        for (int i = allItems.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            Transform temp = allItems[i];
            allItems[i] = allItems[randomIndex];
            allItems[randomIndex] = temp;
        }

        int count = Mathf.Min(displayCount, allItems.Count);
        for (int i = 0; i < count; i++)
        {
            allItems[i].gameObject.SetActive(true);
            allItems[i].SetSiblingIndex(i);
        }
    }

    public void OnClickItemButton(ShopItem item)
    {
        if (item == null) return;
        selectedItem = item;

        if (confirmNameText != null)
        {
            confirmNameText.text = $"{item.itemName} を購入しますか？";
        }
        if (confirmPriceText != null)
        {
            confirmPriceText.text = "価格未定";
        }

        OpenYesNo();
    }

    public void OpenYesNo() { YesNoPanel.SetActive(true); }
    public void CloseYesNo() { YesNoPanel.SetActive(false); }

    public void OnClickNext()
    {
        if (selectedItem != null)
        {
            ApplyItemEffect(selectedItem);
        }
        CloseYesNo();
    }

    private void ApplyItemEffect(ShopItem item)
    {
        // 1. 現在の重複回数（stackCount）に対応するCSVの数値を確実に読み込む
        item.LoadDataFromCSV();

        // 2. 効果値と重複回数を PlayerPrefs に保存（別シーンで使えるようにする）
        PlayerPrefs.SetFloat($"Ability_{item.itemId}_Value", item.abilityValue);
        PlayerPrefs.SetInt($"Item_{item.itemId}_Stack", item.stackCount);

        Debug.Log($"「{item.itemName}」(ID:{item.itemId}) 重複{item.stackCount}回目を購入！ 効果値: {item.abilityValue}");

        // 3. 次回の購入に備えて重複回数を +1 する（最大15回）
        if (item.stackCount < 15)
        {
            item.stackCount++;
            item.LoadDataFromCSV(); // 次回用の数値に更新しておく
        }

        PlayerPrefs.SetInt($"Item_{item.itemId}_NextStack", item.stackCount);
        PlayerPrefs.Save();
    }

    public void ChangeScene()
    {
        SceneManager.LoadScene("SentakuScene");
    }
}
