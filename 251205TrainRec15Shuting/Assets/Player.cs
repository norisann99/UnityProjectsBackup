using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public GameObject tamaPrefab;
    // ゲームオブジェクトを入れる箱 tamaを作ります

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 弾生成(発生させるもの、発生させる位置、発生させる向き)
            // プレイヤーの少し前(Z方向に2m)に生成
            Instantiate(tamaPrefab, transform.position + Vector3.forward * 2, Quaternion.identity);
        }

        // スムーズな移動のための速度設定（インスペクターで変更可能にするためpublic変数を推奨しますが、
        // ここでは直接計算に入れています。必要に応じて public float speed = 10f; などをクラスに追加してください）
        float speed = 10f;

        if (Input.GetKey(KeyCode.RightArrow)) // 押しっぱなしに対応
        {
            transform.position += Vector3.right * speed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.LeftArrow)) // 押しっぱなしに対応
        {
            transform.position += Vector3.left * speed * Time.deltaTime;
        }
    }  
 
    
}
