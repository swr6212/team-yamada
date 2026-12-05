
using UnityEngine;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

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

    public static void LoadCSV()
    {
        bukiDataList.Clear();
        isLoaded = false;

        string csvText = null;

        string path = Path.Combine(
            Application.streamingAssetsPath,
            "buki.csv"
        );

        if (File.Exists(path))
        {
            csvText = File.ReadAllText(path);
        }

        if (string.IsNullOrEmpty(csvText))
        {
            Debug.LogError("CSVを読み込めません：" + path);
            return;
        }

        string[] lines = csvText.Split(
            new[] { '\r', '\n' },
            StringSplitOptions.RemoveEmptyEntries
        );

        for (int i = 1; i < lines.Length; i++)
        {
            string[] values = lines[i].Split(',');

            if (values.Length < 5)
            {
                Debug.LogWarning("CSV形式が不正です。行：" + (i + 1));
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
                Debug.LogWarning("CSV数値が不正です。行：" + (i + 1));
                continue;
            }

            data.specialAbility = values[3].Trim();

            if (bukiDataList.ContainsKey(data.ID))
                continue;

            bukiDataList.Add(data.ID, data);
        }

        isLoaded = true;

        Debug.Log(
            "buki.csv読み込み完了！ 登録数：" +
            bukiDataList.Count
        );
    }

    public static BukiData GetBukiData(int ID)
    {
        if (!isLoaded)
            LoadCSV();

        if (bukiDataList.TryGetValue(ID, out BukiData data))
            return data;

        Debug.LogWarning("杖IDが見つかりません：" + ID);
        return null;
    }

    public static int GetSlotCount(int ID)
    {
        BukiData data = GetBukiData(ID);

        if (data == null)
            return 0;

        return data.slotCount;
    }

    public static List<BukiData> GetAllBukiData()
    {
        if (!isLoaded)
            LoadCSV();

        return new List<BukiData>(bukiDataList.Values);
    }
}
