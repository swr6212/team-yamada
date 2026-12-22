using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerShoot : MonoBehaviour
{
    [Header("通常弾")]
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform firePoint;
    [SerializeField] private TextAsset csv;
    [SerializeField] private List<PlayerStatus> playerStatusList;

    [Header("曲射弾")]
    [SerializeField] private GameObject arcBullet;
    [SerializeField] private float flightTime = 1;

    private float fireTimer = 0;
    private int attackPower = 3;
    private int level = 1;
    private bool isIndirectFire = false;
    
    void Awake()
    {
        if(csv == null)
        {
            Debug.LogError("CSV file is not assigned in the inspector.");
            return;
        }
        playerStatusList = PlayerStatusLoader.Load(csv);
        UpdateAttackPower();
    }

    // Update is called once per frame
    void Update()
    {
        fireTimer += Time.deltaTime;
        IsIndirectFire();
        if (fireTimer >= PlayerData.FireInterval)
        {
            Shoot();
            fireTimer = 0;
        }
    }

    private void Shoot()
    {
        UpdateAttackPower();
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        if(isIndirectFire)
        {
            ShootArc(ray);
            return;
        }
        Plane plane = new Plane(Vector3.up, firePoint.position);
        if (plane.Raycast(ray, out float distance))
        {
            Vector3 intersection = ray.GetPoint(distance);
            Vector3 newdirection = intersection - firePoint.position;
            newdirection.y = 0;
            if (newdirection.z <= 0)
            {
                return;
            }
            GameObject newbullet = Instantiate(bullet, firePoint.position, Quaternion.identity);
            MoveBullet bulletMove = newbullet.GetComponent<MoveBullet>();
            bulletMove.MoveDirection(newdirection);
            bulletMove.SendDamage(attackPower);
        }
    }

    private void UpdateAttackPower()
    {
        level = PlayerData.Level;
        if (playerStatusList == null || level < 1 || level > playerStatusList.Count)
        {
            Debug.LogError("Invalid player level: " + level);
            return;
        }        
        attackPower = playerStatusList[level - 1].attack;
    }

    public void IsIndirectFire()
    {
        if(Mouse.current.rightButton.wasPressedThisFrame)
        {
            isIndirectFire = !isIndirectFire;
        }
    }

    void ShootArc(Ray ray)
    {
        // ① マウスが指した場所を調べる。何にも当たらなければ撃たない
        if (!Physics.Raycast( ray, out RaycastHit hit))
        {
            return;
        }

        // ② 発射位置から当たった場所までの「差」を出す（高さも含める）
        Vector3 direction = hit.point - firePoint.position;

        // ③ 後ろ向きには撃たない
        if (direction.z <= 0)
        {
            return;
        }

        // ④ 横の速さ：差を飛ぶ時間で割ると、時間ぴったりで届く速度になる
        Vector3 velocity = direction / flightTime;

        // ⑤ 重力で落ちる分だけ、上向きの速さを足す
        velocity.y += -Physics.gravity.y * flightTime / 2;

        // ⑥ 曲射の弾を、発射位置に作る
        GameObject newbullet = Instantiate(arcBullet, firePoint.position, Quaternion.identity);

        // ⑦ 弾に初速と攻撃力を渡す
        MoveBullet bulletMove = newbullet.GetComponent<MoveBullet>();
        bulletMove.IndirectFire(velocity);
        bulletMove.SendDamage(attackPower);
    }
}
