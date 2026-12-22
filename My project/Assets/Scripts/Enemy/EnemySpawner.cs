using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField]private List<Transform> slots;
    [SerializeField] private List<WaveData> waveDatas;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private float damageZ;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private TextAsset csv;
    List<EnemyStatus> enemyList;
    private int currentWave = 0;
    private float waveTimer;
    private float spawnTimer;
    int spawnedRows = 0;//出した数
    [SerializeField] private GameObject turret;// 砲台のプレハブ
    [SerializeField] private List<Transform> turretsPos;// 砲台を置く場所（List<Transform>）
    [SerializeField] private Transform target;// 砲台が狙う相手（Transform）
    [SerializeField] private float revaivalTime = 5;// 復活するまでの秒数（float、初期値 5）
    private GameObject[] turrets;// 出した砲台を覚える配列（GameObject[]）
    float[] revaivalTimes;// 場所ごとの復活タイマー（float[]）
    
     void  Start()
    {
        ShowWaveText(); 
        enemyList = EnemyStatusLoader.Load(csv);
        // turrets = new ○○[大きさ];        型は GameObject
        turrets = new GameObject [turretsPos.Count];
        // revaivalTimes = new ○○[大きさ];  型は float
        revaivalTimes = new float [turretsPos.Count];
        // for で全部の場所に SpawnTurret(i)
        for(int i = 0; i < turretsPos.Count; i++)
        {
            SpawnTurret(i);
        }
    }


    void Update()
    {
        waveTimer += Time.deltaTime;
        if (currentWave >= waveDatas.Count)
        {
            return;
        }
        WaveData waveData = waveDatas[currentWave];
        if (waveTimer >= waveData.waveDuration)
        {
            currentWave++;
            if(currentWave >= waveDatas.Count)
            {
                gameManager.ShowResult();
                return;
            }
            ShowWaveText();
            waveTimer = 0;
            spawnedRows = 0;
            spawnTimer = 0;
        }
        spawnTimer += Time.deltaTime;
        if(spawnTimer >= waveData.spawnInterval && (waveData.maxSpawnRows <= 0 || spawnedRows < waveData.maxSpawnRows))
        {
            SpawnRow(waveData);
            spawnedRows++;
            spawnTimer = 0;
        }
        UpdateTurrets();
    }

    void SpawnRow(WaveData wave)
    {
        int enemyCount = Random.Range(wave.enemyMinRate, wave.enemyMaxRate + 1);
        List<Transform> forWork = new List<Transform>(slots);
        for(int i = 0; i < enemyCount; i++)
        {
            int enemyNum = Random.Range(0,forWork.Count);
            Vector3 enemyPos = forWork[enemyNum].position;
            EnemyData enemyData = PickEnemy(wave.enemyDatas);
            GameObject newEnemy = Instantiate(enemyData.enemyPrefab, enemyPos, Quaternion.identity);
            Enemy enemy = newEnemy.GetComponent<Enemy>();
            enemy.Setup(enemyData.moveType, playerTransform, damageZ);
            EnemyStatus enemyStatus = enemyList.Find(e  => e.id == enemy.EnemyId
            && e.wave == currentWave + 1);
            if (enemyStatus != null)
            {
                enemy.ApplyStatus(enemyStatus.hp,enemyStatus.attack,enemyStatus.dropExp,enemyStatus.dropCoin);
            }

            forWork.RemoveAt(enemyNum);
        }

    }

    EnemyData PickEnemy(List<EnemyData> enemyDatas)
    {
        float totalWeight = 0;
        foreach (EnemyData enemyData in enemyDatas)
        {
            totalWeight += enemyData.appearanceWeight;
        }
        float randomValue = Random.Range(0f, totalWeight);
        foreach (EnemyData enemyData in enemyDatas)
        {
            randomValue -= enemyData.appearanceWeight;
            if(randomValue <= 0)
            {
                return enemyData;
            }
        }
        return enemyDatas[0];
    }

    void ShowWaveText()
    {
        waveText.text = "WAVE " + (currentWave + 1);
        waveText.gameObject.SetActive(true);
    }

    // SpawnTurret(int i)：i 番目の場所に1体出す
    void SpawnTurret(int i)
    {
        //   場所の位置と向きで生成して、配列の i 番目に入れる
        turrets[i] = Instantiate(turret, turretsPos[i].position, turretsPos[i].rotation);

        //   EnemyShooter を取り出し、SetTarget に相手を渡す
        EnemyShooter enemyShooter = turrets[i].GetComponent<EnemyShooter>();
        enemyShooter.SetTarget(target);
    }
 
  

    // UpdateTurrets()：倒された砲台を数える
    void UpdateTurrets()
    {
        //   場所の数だけ for で回す
        for (int i = 0; i < turretsPos.Count; i++)
        {
            // 砲台が生きていれば（null でなければ）飛ばす
            if (turrets[i] != null)
            {
                continue;
            }
            revaivalTimes[i] += Time.deltaTime;

            if(revaivalTimes[i] >= revaivalTime)
            {
                SpawnTurret (i);
                revaivalTimes[i] = 0;
            }
        }
    }
   
    //     i 番目のタイマーに Time.deltaTime を足す
    //     秒数に達したら SpawnTurret(i) を呼び、タイマーを 0 に戻す

}


