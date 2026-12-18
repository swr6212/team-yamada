
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerStatusUI : MonoBehaviour
{
    [Header("CSVデータ")]
    [SerializeField] private TextAsset playerStatusCSV;

    [Header("表示するID")]
    [SerializeField] private int currentStatusID = 1;

    [Header("STATUS表示")]
    [SerializeField] private TMP_Text idText;
    [SerializeField] private TMP_Text attackText;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text needExpText;

    private List<PlayerStatus> statusList;

    private void Start()
    {
        if (playerStatusCSV == null)
        {
            Debug.LogError("PlayerStatusのCSVが設定されていません");
            return;
        }

        statusList = PlayerStatusLoader.Load(playerStatusCSV);

        ShowStatus(currentStatusID);
    }

    // 指定したIDのSTATUSを表示
    public void ShowStatus(int id)
    {
        if (statusList == null)
            return;

        PlayerStatus status =
            statusList.Find(s => s.id == id);

        if (status == null)
        {
            Debug.LogWarning("STATUSが見つかりません ID：" + id);
            return;
        }

        currentStatusID = id;

        idText.text = "ID : " + status.id;
        attackText.text = "ATTACK : " + status.attack;
        hpText.text = "HP : " + status.hp;
        needExpText.text = "NEXT EXP : " + status.needExp;
    }
}
