using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tama : MonoBehaviour
{
    // 玉のスピード（Inspectorで調整可能）
    public float speed = 0.1f;

    // Start is called before the first frame update
    void Start()
    {
        // 5秒後に自動で消える（画面外に出た時などのため）
        Destroy(gameObject, 5f);
    }

    // Update is called once per frame
    void Update()
    {
        // speedを掛けることで速度を調整
        transform.Translate(Vector3.forward * speed);
    }

    // トリガー（Is Triggerオン）にも衝突（オフ）にも両方対応
    private void OnTriggerEnter(Collider other)
    {
        HandleHit(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        HandleHit(collision.gameObject);
    }

    private void HandleHit(GameObject hitObject)
    {
        // 相手が敵かどうかを徹底チェック
        Enemy enemy = hitObject.GetComponentInParent<Enemy>();
        if (enemy != null || hitObject.CompareTag("Enemy"))
        {
            if (enemy != null)
            {
                enemy.TakeDamage();
            }
            
            // 弾を消す
            Destroy(gameObject);
        }
    }
}

