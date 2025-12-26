using UnityEngine;

public class Player2 : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject tama;
    public bool isControllable = true;

    void Start()
    {
        // プレイヤーが動的に生成される場合、自動的にGameManagerを見つける
        if (gameManager == null)
        {
            gameManager = GameObject.FindObjectOfType<GameManager>();
        }
    }

    void Update()
    {
        if (!isControllable) return;

        // 移動処理
        if (Input.GetKeyDown(KeyCode.RightArrow)) transform.position += Vector3.right;
        if (Input.GetKeyDown(KeyCode.LeftArrow)) transform.position += Vector3.left;

        // 玉の発射
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(tama, transform.position + Vector3.forward * 2, Quaternion.identity);
        }
    }

    // 初心者向けのシンプルな衝突判定
    void OnCollisionEnter(Collision collision)
    {
        // ぶつかった相手のタグが Enemy のとき
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // GameManagerのHPを減らす
            if (gameManager != null)
            {
                gameManager.playerHitPoint--;
            }
            
            // ぶつかった相手（Enemy）を消去する
            Destroy(collision.gameObject);
        }
    }
}
