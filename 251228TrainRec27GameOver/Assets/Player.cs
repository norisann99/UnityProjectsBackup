using UnityEngine;

public class Player : MonoBehaviour
{
    // GameManagerへの参照（Inspectorからドラッグ＆ドロップ）
    public GameManager gameManager;

    void Update()
    {
        // ゲームオーバーでない場合のみ、移動できる
        if (!gameManager.isGameOver)
        {
            // 右矢印キーが押されたら
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                // 右に1移動する
                transform.position += Vector3.right;
            }
            // 左矢印キーが押されたら
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                // 左に1移動する
                transform.position += Vector3.left;
            }
            // 下矢印キーが押されたら
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                // 後ろに1移動する
                transform.position += Vector3.back;
            }
            // 上矢印キーが押されたら
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                // 前に1移動する
                transform.position += Vector3.forward;
            }
        }
    }
}
