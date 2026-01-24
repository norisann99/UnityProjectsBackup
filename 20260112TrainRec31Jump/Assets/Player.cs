using UnityEngine;

public class Player : MonoBehaviour
{
    public Rigidbody playerRB; // Rigidbodyを格納する変数
    public bool isGrounded;    // 接地判定用のフラグ

    void Start()
    {
        // 自分のオブジェクトについている Rigidbody を取得して変数に入れる
        playerRB = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // スペースキーが押された、かつ 地面にいる（isGroundedがtrue）時だけ実行
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            // 上向きに力を加える（500の力）
            playerRB.AddForce(Vector3.up * 500);
        }
    }

    // 足元のセンサー（Is Triggerにチェックを入れたCollider）が地面に触れたとき
    void OnTriggerEnter(Collider other)
    {
        isGrounded = true;
        Debug.Log("接地しました: " + isGrounded);
    }

    // 足元のセンサーが地面から離れたとき
    void OnTriggerExit(Collider other)
    {
        isGrounded = false;
        Debug.Log("ジャンプしました: " + isGrounded);
    }
}
