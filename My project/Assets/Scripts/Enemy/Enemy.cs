using UnityEngine;
using System.Collections;

public enum MoveType
{
    Normal,
    Stop,
    Accelerate,
    Shoot
}

public class Enemy : MonoBehaviour
{
    [SerializeField] private int hp;
    [SerializeField] private float moveSpeed = 2;
    [SerializeField] private float changeZ;
    [SerializeField] private float acceleration;
    [SerializeField] private MoveType moveType;
    [SerializeField] private EnemyShooter enemyShooter;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private int damage;
    [SerializeField] private float homingZ;
    [SerializeField] private float stopDuration;
    [SerializeField]private float dropRate = 0.5f; //ドロップ率
    [SerializeField]private int dropWeaponId = 0; //ドロップする武器のID
    [SerializeField]private int dropMoney = 0;//ドロップする金額
    [SerializeField] private int dropExp = 1;
    [SerializeField] private int enemyId;
    private int nowhp;
    private bool hasTriggered = false;//発動したか
    private float damageZ = -100;
    private Transform playerTransform;
    bool isStop = false;
    float stopTimer = 0;

    [Header("ダメージ演出")]
    private Renderer[] renderers; //敵の見た目を覚える配列
    private Color[] colors; //元の色を覚える配列
    [SerializeField] private float redTime = 0.1f;

    void Awake()
    {
        nowhp = hp;
        if(enemyShooter != null )
        {
            enemyShooter.enabled = false;
        }

        // モデルが子オブジェクトに分かれているので、まとめて取得する
        renderers = GetComponentsInChildren<Renderer> ();

        // 連続で当たると赤い状態を「元の色」として覚えてしまうので、最初に保存する
        colors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            colors[i] = renderers[i]. material.color;
        }
    }

    void Update()
    {
        Move();
        if(transform.position.z <= damageZ)
        {
            if(playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
            Destroy(gameObject);
            return;
        }
        if (!hasTriggered)
        {
            if (transform.position.z <= changeZ)
            {
                switch (moveType)
                {
                    case MoveType.Normal:
                        break;
                    case MoveType.Stop:
                        isStop = true;
                        stopTimer = 0;
                        break;
                    case MoveType.Accelerate:
                        moveSpeed *= acceleration;
                        break;
                    case MoveType.Shoot:
                        isStop = true;
                        stopTimer = 0;
                        if (enemyShooter != null)
                        {
                            enemyShooter.enabled = true;
                        }
                        break;
                }
                hasTriggered = true;
            }
        }
        if (isStop)
        {
            stopTimer += Time.deltaTime;
            if (stopTimer >= stopDuration)
            {
                isStop = false;
            }
        }
        if (stopTimer >= stopDuration && enemyShooter != null && enemyShooter.enabled)
        {
            enemyShooter.enabled = false;
        }
    }

    public void TakeDamage(int damage)
    {
        if(nowhp <= 0)
        {
            return;
        }
        nowhp -= damage;
        if (nowhp <= 0)
        {
            Destroy(gameObject);
            GameManager.AddDefeatedEnemy();
            GameManager.AddScore(10);
            PlayerData.AddMoney(dropMoney);
            PlayerData.AddExp(dropExp);
            if (dropWeaponId > 0 && Random.value < dropRate)
            {
                WeaponsManager.AddWeapon(dropWeaponId);
            }
        }
        else
        {
            StartCoroutine(DamageChangeColor());
        }
            
    }

    private void Move()
    {
        if(isStop)
        {
            return;
        }
        if(playerTransform != null && homingZ >= transform.position.z)
        {
            Vector3 direction = (playerTransform.position - transform.position);
            direction.y = 0;
            direction.z = -1;
            direction.x = Mathf.Clamp(direction.x, -1, 1);
            direction = direction.normalized;
            transform.Translate(direction * moveSpeed * Time.deltaTime, Space.World);
        }
        else
        {
            transform.Translate(Vector3.back * moveSpeed * Time.deltaTime, Space.World);
        }
    }

    public void Setup(MoveType type, Transform playerTransform, float damageZ)
    {
        moveType = type;
        this.playerTransform = playerTransform;
        this.damageZ = damageZ;
        if(playerTransform != null)
        {
            playerHealth = playerTransform.GetComponent<PlayerHealth>();
        }
    }

    public void ApplyStatus(int hp,int attack,int dropExp,int dropCoin)
    {
        this.hp = hp;
        nowhp = hp;
        damage = attack;
        this.dropExp = dropExp;
        dropMoney = dropCoin;
    }

    public int EnemyId
    {
        get { return enemyId; }
    }

    // 一瞬で戻すと見えないので、少し待ってから元の色にする
    IEnumerator DamageChangeColor()
    {
       for(int i = 0; i < renderers.Length; i++) 
       {
            renderers[i].material.color = Color.red;
       }

        yield return new WaitForSeconds(redTime);
       
       for(int i = 0; i < renderers.Length; i++)
       {
            renderers[i].material.color = colors[i];
       }
    }
}
