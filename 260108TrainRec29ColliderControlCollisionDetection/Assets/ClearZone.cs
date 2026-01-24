using UnityEngine;

public class ClearZone : MonoBehaviour
{
    // 次のステップで GameManager と連携させるための変数（準備）
public GameManager gameManager;
   // GameManagerへの参照


    // 何かがこのコライダー（Is Triggerオン）に入った時に呼ばれる
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("ゲームクリア！侵入を検知しました。");
        
        /* 
        // GameManager が準備できたらこれを使います   */
        if (gameManager != null)
        {
            gameManager.gameClear = true;
        }
    
    }
}

