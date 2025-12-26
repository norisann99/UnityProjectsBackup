using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WingmanController : MonoBehaviour
{
    [Header("追随設定")]
    public Transform leader;        // 追随する対象（中央のPlayer）
    public float offsetX = 0f;      // リーダーからのX方向のオフセット
    public float offsetZ = 0f;      // リーダーからのZ方向のオフセット
    
    [Header("射撃連動")]
    public bool syncShooting = true; // リーダーと同時に射撃するか
    
    private Player leaderScript;     // リーダーのPlayerスクリプト
    private Player myScript;         // 自分のPlayerスクリプト
    
    void Start()
    {
        // 自分のPlayerスクリプトを取得
        myScript = GetComponent<Player>();
        
        // リーダーのPlayerスクリプトを取得
        if (leader != null)
        {
            leaderScript = leader.GetComponent<Player>();
        }
    }
    
    void Update()
    {
        // リーダーが存在しない場合は何もしない
        if (leader == null) return;
        
        // リーダーの位置に追随
        FollowLeader();
        
        // リーダーと同時に射撃
        if (syncShooting && leaderScript != null && myScript != null)
        {
            SyncShooting();
        }
    }
    
    // リーダーの位置に追随する
    void FollowLeader()
    {
        // リーダーの位置 + オフセット = 自分の位置
        Vector3 targetPosition = new Vector3(
            leader.position.x + offsetX,
            transform.position.y,  // Y座標は変えない
            leader.position.z + offsetZ
        );
        
        // 位置を更新
        transform.position = targetPosition;
    }
    
    // リーダーと同時に射撃する
    void SyncShooting()
    {
        // Spaceキーが押されたかを検出
        // リーダーが操作可能で、Spaceキーが押された瞬間を検出
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 自分も弾を発射（tamaがnullでないか確認）
            if (myScript != null && myScript.tama != null)
            {
                Instantiate(myScript.tama, transform.position + Vector3.forward * 2, Quaternion.identity);
            }
            else
            {
                Debug.LogWarning($"{gameObject.name}: Tamaが設定されていません");
            }
        }
    }
}
