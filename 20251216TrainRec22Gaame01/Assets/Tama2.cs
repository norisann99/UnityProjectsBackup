using UnityEngine;

public class Tama2 : MonoBehaviour
{
    public float speed = 0.5f;

    void Start()
    {
        // 5秒後に自動消滅
        Destroy(gameObject, 5f);
    }

    void Update()
    {
        // 前進
        transform.Translate(Vector3.forward * speed);
    }

    // 初心者向けのシンプルな衝突判定
    void OnCollisionEnter(Collision collision)
    {
        // ぶつかった相手のタグが Enemy のとき
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // 敵を消す
            Destroy(collision.gameObject);
            
            // 自分（弾）も消す
            Destroy(gameObject);
        }
    }
}
