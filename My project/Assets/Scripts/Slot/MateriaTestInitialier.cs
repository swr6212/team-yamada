using UnityEngine;

public class MateriaTestInitializer : MonoBehaviour
{
    private void Start()
    {
        // ID：1のマテリアをまだ持っていない場合だけ追加
        var words = WordsManager.AllGetWords();

        bool hasMateria = words.Exists(
            w => w != null && w.whichWords == 1
        );

        if (!hasMateria)
        {
            WordsManager.AddWords(1, 5);

            Debug.Log("テスト用マテリアID：1を5個追加しました");
        }
    }
}