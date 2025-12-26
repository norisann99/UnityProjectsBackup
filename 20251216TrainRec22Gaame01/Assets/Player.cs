using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public GameObject tama;
    public GameManager gameManager;
    
    
    [Header("操作設定")]
    public bool isControllable = true;  // このPlayerは操作可能か？
    
    [Header("移動制限")]
    public float xRange = 18.0f; // 左右に動ける限界値（味方がはみ出さないように少し内側に設定）
    
    // Start is called before the first frame update
    void Start()
    {
        // シーン内のGameManagerを自動的に探して紐付ける
        if (gameManager == null)
        {
            gameManager = GameObject.FindObjectOfType<GameManager>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        // 操作可能なPlayerだけがキー入力に反応
        if (!isControllable) return;
        
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            transform.position += Vector3.right;
        }
        
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            transform.position += Vector3.left;
        }

        // --- 壁を突き抜けないための制限処理 ---
        float x = transform.position.x;
        float y = transform.position.y;
        float z = transform.position.z;

        // X座標が xRange を超えないように「クランプ（固定）」する
        x = Mathf.Clamp(x, -xRange, xRange);

        // 制限した値を反映させる
        transform.position = new Vector3(x, y, z);
        // ------------------------------------

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(tama, transform.position + Vector3.forward * 2, Quaternion.identity);
        }
    }

    // 物理的な衝突（Is Triggerがオフの時）
    private void OnCollisionEnter(Collision collision)
    {
        ExecuteHit(collision.gameObject);
    }

    // 重なり検知（Is Triggerがオンの時）
    private void OnTriggerEnter(Collider other)
    {
        ExecuteHit(other.gameObject);
    }

    // 共通の当たり判定処理
    private void ExecuteHit(GameObject hitObject)
    {
        // ヒットした相手、またはその親に Enemy スクリプトがついているか確認
        Enemy enemy = hitObject.GetComponentInParent<Enemy>();
        GameObject targetEnemy = null;

        if (enemy != null)
        {
            targetEnemy = enemy.gameObject;
        }
        // 【保険】スクリプトが見つからなくても、名前に "Enemy" と入っていれば敵とみなす
        else if (hitObject.name.Contains("Enemy") || hitObject.CompareTag("Enemy"))
        {
            targetEnemy = hitObject;
        }

        // 敵が見つかり、まだ消えていない場合
        if (targetEnemy != null && targetEnemy.activeSelf)
        {
            // 操作可能なメインプレイヤーが当たった時だけHPを減らす
            if (isControllable && gameManager != null)
            {
                if (gameManager.playerHitPoint > 0)
                {
                    gameManager.playerHitPoint--;
                }
                // どの敵を消したかコンソールに表示
                Debug.Log($"[Collision Success] {targetEnemy.name} を破壊しました。残りHP: {gameManager.playerHitPoint}");
            }
            
            // 即座に見えなくして、削除する
            targetEnemy.SetActive(false);
            Destroy(targetEnemy);
        }
    }
}









