
using UnityEngine;
using System;
using System.Collections.Generic;
using System.Globalization;

#if UNITY_EDITOR
using UnityEditor;
#endif

// 杖のデータ
[Serializable]
public class BukiData
{
    public int ID;
    public int attackPower;
    public int slotCount;
    public string specialAbility;
    public float specialValue;
}

public static class BukiCSVManager
{
    private static Dictionary<int, BukiData> bukiDataList =
        new Dictionary<int, BukiData>();

    private static bool isLoaded = false;

    // CSV読み込み
    public static void LoadCSV()
    {
        bukiDataList.Clear();
        isLoaded = false;

        string csvText = null;

#if UNITY_EDITOR
        // Assets/CSV/buki.csv から読み込む
        TextAsset csv =
            AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/CSV/buki.csv");

        if (csv != null)
        {
            csvText = csv.text;
        }
#else
        Debug.LogError(
            "ビルド版ではAssets/CSVから直接読み込めません。"
            + "ビルド用にはStreamingAssetsへの配置が必要です。"
        );
        return;
#endif

        if (string.IsNullOrEmpty(csvText))
        {
            Debug.LogError(
                "CSV/buki.csv が見つかりません！\n"
                + "Assets/CSV/buki.csv に配置してください。"
            );
            return;
        }

        string[] lines = csvText.Split(
            new[] { '\r', '\n' },
            StringSplitOptions.RemoveEmptyEntries
        );

        // 1行目はヘッダーなので飛ばす
        for (int i = 1; i < lines.Length; i++)
        {
            string[] values = lines[i].Split(',');

            if (values.Length < 5)
            {
                Debug.LogWarning(
                    "CSVのデータ形式が不正です。行：" + (i + 1)
                );
                continue;
            }

            BukiData data = new BukiData();

            bool valid =
                int.TryParse(values[0].Trim(), out data.ID) &&
                int.TryParse(values[1].Trim(), out data.attackPower) &&
                int.TryParse(values[2].Trim(), out data.slotCount) &&
                float.TryParse(
                    values[4].Trim(),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out data.specialValue
                );

            if (!valid)
            {
                Debug.LogWarning(
                    "CSVの数値が不正です。行：" + (i + 1)
                );
                continue;
            }

            data.specialAbility = values[3].Trim();

            if (bukiDataList.ContainsKey(data.ID))
            {
                Debug.LogWarning(
                    "杖IDが重複しています：" + data.ID
                );
                continue;
            }

            bukiDataList.Add(data.ID, data);
        }

        isLoaded = true;

        Debug.Log(
            "buki.csv読み込み完了！ 登録数："
            + bukiDataList.Count
        );
    }

    // 杖データを取得
    public static BukiData GetBukiData(int ID)
    {
        if (!isLoaded)
        {
            LoadCSV();
        }

        if (bukiDataList.TryGetValue(ID, out BukiData data))
        {
            return data;
        }

        Debug.LogWarning("杖IDが見つかりません：" + ID);
        return null;
    }

    // 杖のスロット数を取得
    public static int GetSlotCount(int ID)
    {
        BukiData data = GetBukiData(ID);

        if (data == null)
        {
            return 0;
        }

        return data.slotCount;
    }

    // 全杖データを取得
    public static List<BukiData> GetAllBukiData()
    {
        if (!isLoaded)
        {
            LoadCSV();
        }

        return new List<BukiData>(bukiDataList.Values);
    }
}
