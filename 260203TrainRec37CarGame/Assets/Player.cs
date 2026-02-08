using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody playerRb;
    public bool isGrounded;
    public int jumpPower = 400;
    public GameManager gameManager; // GameManagerスクリプトへの参照

    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // ゲーム終了（クリアかオーバー）してない時だけジャンプ可能
        if (!gameManager.isGameClear && !gameManager.isGameOver && isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            playerRb.AddForce(Vector3.up * jumpPower);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        isGrounded = true;
    }

    void OnTriggerExit(Collider other)
    {
        isGrounded = false;
    }
}
