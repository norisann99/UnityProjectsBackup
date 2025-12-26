using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    public GameManager gameManager;

    // Enemyの体力（何回玉が当たったら破壊されるか）
    public int health = 5;
    
    private Renderer enemyRenderer;
    private Vector3 originalScale;
    
    // Start is called before the first frame update
    void Start()
    {
        enemyRenderer = GetComponent<Renderer>();
        originalScale = transform.localScale;

        // シーン内のGameManagerを自動的に探して紐付ける
        if (gameManager == null)
        {
            gameManager = GameObject.FindObjectOfType<GameManager>();
        }
    }

    // Update is called once per frame
    void Update()
    {
          transform.Translate(Vector3.back * 0.01f);     
    }

    private void OnCollisionEnter(Collision collision)
    {
        // 玉に当たった場合
        if (collision.gameObject.tag == "Tama")
        {
            TakeDamage();
        }
    }
    
    // 玉が当たった時に呼ばれるメソッド
    public void TakeDamage()
    {
        health--;
        
        // 色を徐々に暗くする（ダメージを受けたことを視覚的に表現）
        if (enemyRenderer != null)
        {
            Color currentColor = enemyRenderer.material.color;
            enemyRenderer.material.color = currentColor * 0.8f;
        }
        
        // サイズを少し小さくする（削られていく感じを表現）
        transform.localScale *= 0.9f;
        
        // 体力が0以下になったら破壊
        if (health <= 0)
        {
            // 消滅する直前にスコアを加算
            if (gameManager != null)
            {
                gameManager.score += 1;
                Debug.Log("Score Updated: " + gameManager.score);
            }
            
            Destroy(gameObject);
        }
    }

}
