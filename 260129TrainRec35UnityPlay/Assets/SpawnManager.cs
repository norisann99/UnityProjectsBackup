using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 4.0f;
    private float timer;
    public GameManager gameManager; // GameManagerスクリプトへの参照

    void Update()
    {
        // ゲームが進行中の場合のみ敵を生成
        if (!gameManager.isGameClear && !gameManager.isGameOver)
        {
            timer += Time.deltaTime;

            if (timer >= spawnInterval)
            {
                Instantiate(enemyPrefab, transform.position, Quaternion.identity);
                timer = 0;
            }
        }
    }
}
