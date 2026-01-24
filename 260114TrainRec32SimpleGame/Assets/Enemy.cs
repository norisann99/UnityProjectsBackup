using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 0.1f;
    private GameManager gameManager;

    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void Update()
    {
        // ゲームが進行中（クリアでもオーバーでもない）の場合のみ移動
        if (!gameManager.isGameClear && !gameManager.isGameOver)
        {
            transform.Translate(Vector3.back * speed* Time.deltaTime);
            

            if (transform.position.z < -20)
            {
                gameManager.point++;
                Destroy(gameObject);
            }
        }
    }

    // 他のオブジェクト（Player）と衝突した際に呼ばれる
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            gameManager.isGameOver = true;
        }
    }
}
