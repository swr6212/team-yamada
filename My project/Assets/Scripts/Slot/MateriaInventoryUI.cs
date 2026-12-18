
using System.Collections.Generic;
using UnityEngine;

public class MateriaInventoryUI : MonoBehaviour
{
    [Header("マテリア一覧")]
    [SerializeField]
    private Transform inventoryRoot;

    [Header("更新間隔")]
    [SerializeField, Min(0.01f)]
    private float refreshInterval = 0.1f;

    private readonly List<GridMateriaItem> materiaItems =
        new List<GridMateriaItem>();

    private float timer;

    private void Awake()
    {
        if (inventoryRoot == null)
        {
            inventoryRoot = transform;
        }

        // 非表示のものも含めて取得
        GridMateriaItem[] items =
            inventoryRoot.GetComponentsInChildren<GridMateriaItem>(true);

        materiaItems.AddRange(items);
    }

    private void Start()
    {
        RefreshInventory();
    }

    private void Update()
    {
        timer += Time.unscaledDeltaTime;

        if (timer >= refreshInterval)
        {
            timer = 0f;
            RefreshInventory();
        }
    }

    // 所持数に応じて表示を更新
    public void RefreshInventory()
    {
        foreach (GridMateriaItem item in materiaItems)
        {
            if (item == null)
                continue;

            // 杖に装着されているものは操作しない
            if (item.transform.parent != inventoryRoot)
                continue;

            int count =
                WordsManager.GetWordsCount(item.WordsID);

            bool shouldShow = count > 0;

            if (item.gameObject.activeSelf != shouldShow)
            {
                item.gameObject.SetActive(shouldShow);
            }
        }
    }
}
