using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int point = 0;
    public bool isGameClear = false;
    public bool isGameOver = false;

    public GameObject gameClearText; // GameClearテキストのGameObject
    public GameObject gameOverText;  // GameOverテキストのGameObject

    void Start()
    {
        // ゲーム開始時は両方のテキストを非表示にする
        gameClearText.SetActive(false);
        gameOverText.SetActive(false);
    }

    void Update()
    {
        // ポイントが3点以上になったらゲームクリア
        if (point >= 3)
        {
            isGameClear = true;
        }

        // ゲームクリアになったらGameClearTextを表示
        if (isGameClear)
        {
            gameClearText.SetActive(true);
        }

        // ゲームオーバーになったらGameOverTextを表示
        if (isGameOver)
        {
            gameOverText.SetActive(true);
        }
    }
}
