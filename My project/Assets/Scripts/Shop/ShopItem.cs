using UnityEngine;
using TMPro;

public class ShopItem : MonoBehaviour
{

    [Header("ボタンごとにInspectorで設定")]
    public int itemId = 1; //CSVのIDと合わせる（1：火、２：風、３：氷）
    public string itemName = "火"; //確認画面に出す名前
    [Range(1, 15)]
    public int stackCount = 1; //重複回数（1～15回目）

    [Header("所持数とUI設定")]
    [Range(0, 99)]
    public int ownedCount = 0;      // 所持数（初期値0、最大99）
    public TMP_Text countText;      // Text (TMP) を紐づけられるように変更


    [Header("CSVから自動で読み込まれる数値")]
    public float abilityValue;  //該当する重複回数の数値（少数があるからfloat型）

    //Resourcesフォルダに入れたCSVファイル名を指定
    private const string CSV_FILE_NAME = "items";

    void Start()
    {
        UpdateCountUI();
        LoadDataFromCSV();
    }

    // 右上の所持数UIを更新する
    public void UpdateCountUI()
    {
        if (countText != null)
        {
            countText.text = ownedCount.ToString();
        }
    }

    public void LoadDataFromCSV()
    {
        //Resourcesフォルダからcsvを読み込む
        TextAsset csvFile = Resources.Load<TextAsset>(CSV_FILE_NAME);
        if (csvFile == null)
        {
            Debug.LogError("CSVファイルが見つかりません：" + CSV_FILE_NAME);
            return;
        }

        //行ごとに分割
        string[] lines = csvFile.text.Split('\n');

        // 次に買うとき（ownedCount + 1回目、最大15回目まで）のCSV列を参照する
        int targetStack = Mathf.Clamp(ownedCount + 1, 1, 15);


        //1行目（インデックス０）はヘッダ－，2行目（インデックス１）からループ
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line)) continue;

            //カンマで列を分割
            string[] columns = line.Split(',');

            //0行目がID。数値に変換してitemIdと一致するか確認
            if (int.TryParse(columns[0], out int rowId) && rowId == itemId)
            {
                //CSVの列構成：[0]ID、 [1]能力名、[2]重複1回目、[3]重複2回目...
                //「stackCount + 1」が目的の列インデックスになる
                int targetColumnIndex = stackCount + 1;

                if (targetColumnIndex < columns.Length)
                {
                    if (float.TryParse(columns[targetColumnIndex], out float val))
                    {
                        abilityValue = val;
                    }
                }
                break; //該当IDが見つかったらループ終了
            }
        }
    }
}
