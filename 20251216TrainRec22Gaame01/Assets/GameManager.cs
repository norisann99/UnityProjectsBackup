using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; 
using TMPro; // ← これを書き足します

public class GameManager : MonoBehaviour
{
    public int score;
    public TextMeshProUGUI scoreText;
    public int playerHitPoint;
    public TextMeshProUGUI hitPointText; // ヒットポイント表示用のテキスト

    // Start is called before the first frame update
    void Start()
    {
        // ゲーム開始時にスコアをリセット
        score = 0;
        // ヒットポイントの初期値を設定（例: 3）
        playerHitPoint = 3;
    }

    // Update is called once per frame
    void Update()
    {
        scoreText.text = "Score: " + score.ToString();
        
        // ヒットポイントの表示を更新
        if (hitPointText != null)
        {
            hitPointText.text = "HitPoint: " + playerHitPoint.ToString();
        }
    }
}
