using UnityEngine;

public class GameManager : MonoBehaviour
{
    // ゲームオーバー状態を管理するフラグ
    public bool isGameOver = false;

    // 「GAMEOVER」と表示するUIオブジェクト（Inspectorからドラッグ＆ドロップ）
    public GameObject gameOverTextObject;

    void Start()
    {
        // ゲーム開始時は「GAMEOVER」を隠しておく
        if (gameOverTextObject != null)
        {
            gameOverTextObject.SetActive(false);
        }
    }

    void Update()
    {
        // isGameOverがtrueになったら、「GAMEOVER」を表示する
        if (isGameOver)
        {
            if (gameOverTextObject != null)
            {
                gameOverTextObject.SetActive(true);
            }
        }
    }
}
