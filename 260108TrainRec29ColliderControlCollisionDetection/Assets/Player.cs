using UnityEngine;

public class Player : MonoBehaviour
{
    // 後ほど GameManager と連携させるために使用します
    public GameManager gameManager;

    void Update()
    {
        // 1. まず GameManager がちゃんと設定されているか確認
        if (gameManager != null)
        {
            // 2. 次に ゲームクリアが「まだ（false）」の状態かを確認
            if (gameManager.gameClear == false)
            {
                // 3. 全てOKなら、スペースキーの入力を受け付ける
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    transform.Translate(Vector3.forward);
                    Debug.Log("Player moved forward");
                }
            }
        }
    }
}

