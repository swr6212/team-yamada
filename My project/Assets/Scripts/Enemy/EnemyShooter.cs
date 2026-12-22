using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("弾の設定")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;

    [Header("発射設定")]
    [SerializeField] private float fireInterval = 2f;
    [SerializeField] private float bulletSpeed = 10f;

    [Header("プレイヤーの位置")]
    [SerializeField] private Transform playerPos;

    private float timer;

    private void Update()
    {
        if (bulletPrefab == null || firePoint == null)
        {
            return;
        }

        timer += Time.deltaTime;

        if (timer >= fireInterval)
        {
            Shoot();
            timer = 0f;
        }
    }

    private void Shoot()
    {
        // FirePointの正面方向を取得する
        Vector3 direction = firePoint.forward;
        if(playerPos != null)
        {
            direction = (playerPos.position - firePoint.position).normalized;
        }

        // 弾を生成する
        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.LookRotation(direction)
        );

        // 弾にまっすぐ進む方向を設定する
        EnemyBullet bulletScript = bullet.GetComponent<EnemyBullet>();

        if (bulletScript != null)
        {
            bulletScript.SetDirection(direction, bulletSpeed);
        }
    }

    // public の関数 SetTarget を作る。受け取るのは Transform
    public void SetTarget(Transform target)
    {
        //   受け取った値を playerPos に入れる
        playerPos = target;
    }
}
