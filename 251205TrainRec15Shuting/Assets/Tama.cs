using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tama : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // Rigidbodyを使って物理的に飛ばす（敵に当たったときに吹き飛ばすため）
        // 事前にTamaプレハブにRigidbodyコンポーネントを追加してください
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            float speed = 20f; // 弾の速さ
            rb.velocity = transform.forward * speed;
        }
        
        // 3秒後に自動的に消える（画面外に無限に行かないように）
        Destroy(gameObject, 3.0f);
    }

    // Update is called once per frame
    void Update()
    {
        // Rigidbodyで動かすのでUpdateでのTransform移動は不要です
    }
}
