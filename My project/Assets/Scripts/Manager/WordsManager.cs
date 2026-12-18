
using System.Collections.Generic;
using UnityEngine;

public static class WordsManager
{
    static List<TextDataBox> textDataList =
        new List<TextDataBox>();

    // マテリアを追加
    public static void AddWords(int wordsID, int wordsCount)
    {
        if (wordsID < 1 || wordsCount <= 0)
            return;

        TextDataBox textData =
            textDataList.Find(t => t.whichWords == wordsID);

        if (textData != null)
        {
            textData.wordsCount += wordsCount;
        }
        else
        {
            TextDataBox newDataBox = new TextDataBox();
            newDataBox.wordsCount = wordsCount;
            newDataBox.whichWords = wordsID;

            textDataList.Add(newDataBox);
        }
    }

    // 所持マテリア一覧を取得
    public static List<TextDataBox> AllGetWords()
    {
        return new List<TextDataBox>(textDataList);
    }

    // マテリアの所持数を取得
    public static int GetWordsCount(int wordsID)
    {
        if (wordsID < 1)
            return 0;

        TextDataBox dataBox =
            textDataList.Find(t => t.whichWords == wordsID);

        if (dataBox == null)
            return 0;

        return dataBox.wordsCount;
    }

    // マテリアデータを読み込む
    public static void LoadWords(List<TextDataBox> wordsList)
    {
        if (wordsList == null)
            return;

        textDataList.Clear();

        foreach (TextDataBox t in wordsList)
        {
            if (t == null)
                continue;

            AddWords(t.whichWords, t.wordsCount);
        }
    }

    // マテリアを1個消費
    public static bool UseWords(int wordsID)
    {
        if (wordsID < 1)
            return false;

        TextDataBox dataBox =
            textDataList.Find(t => t.whichWords == wordsID);

        if (dataBox == null || dataBox.wordsCount < 1)
            return false;

        dataBox.wordsCount--;

        if (dataBox.wordsCount <= 0)
        {
            textDataList.Remove(dataBox);
        }

        return true;
    }
}
