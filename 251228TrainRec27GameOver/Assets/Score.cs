using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // TextMeshProを使用するために追加

public class Score : MonoBehaviour
{
    public int score;
    public TextMeshProUGUI scoreText; // TextMeshPro用に修正

    // ゲームオーバーかどうかを判定するフラグ（trueでゲーム終了）
    public bool gameOver = false;

    // Startは最初のフレームが更新される前に呼び出されます
    void Start()
    {
        scoreText.text = "Score : " + score;
    }

    // Updateはフレームごとに1回呼び出されます
    void Update()
    {
        // ゲームオーバーではない時だけ実行する
        if (!gameOver)
        {
            // スペースキーが押されたときの処理
            if (Input.GetKeyDown(KeyCode.Space))
            {
                // スコアを1減らす
                score--;
                scoreText.text = "Score : " + score;

                // スコアが0以下になったら
                if (score <= 0)
                {
                    Debug.Log("GameOver!");
                    // ゲームオーバーフラグを立てる
                    gameOver = true;
                }
            }
        }
    }
}
