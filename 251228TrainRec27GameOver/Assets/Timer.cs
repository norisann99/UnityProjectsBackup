using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    // TextMesh Pro コンポーネントへの参照
    public TextMeshProUGUI timerText;

    // GameManagerへの参照（Inspectorからドラッグ＆ドロップ）
    public GameManager gameManager;

    private float timer; // 経過時間を計る変数
    private float maxTime = 10.0f; // 制限時間

    void Start()
    {
        // 自分自身にアタッチされている TextMeshProUGUI コンポーネントを取得
        timerText = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        // ゲームオーバーでない場合のみ、タイマーを更新する
        if (!gameManager.isGameOver)
        {
            // 経過時間を足していく
            timer += Time.deltaTime;

            // 残り時間を計算
            float remainingTime = maxTime - timer;

            // 残り時間が0以下になったら
            if (remainingTime <= 0)
            {
                remainingTime = 0;
                gameManager.isGameOver = true; // ゲームオーバーにする
                Debug.Log("Game Over!");
            }

            // テキスト表示を更新
            timerText.text = "Time Left: " + remainingTime.ToString("F1") + "s";
        }
    }
}
