using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody playerRb; // Rigidbodyコンポーネントを格納する変数  
       private AudioSource jumpSound; // AudioSourceコンポーネントを格納する変数

    // ここでスピードを規定しておけば、いつでもここだけ見ればOK！
    private float moveSpeed = 10.0f; 

    void Start()
    {
       // ゲーム開始時にPlayerのRigidbodyコンポーネントを取得
        playerRb = GetComponent<Rigidbody>();

               // ゲーム開始時にPlayerのAudioSourceコンポーネントを取得
        jumpSound = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
     // スペースキーが押されたらジャンプする
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 上向きに力を加える
            playerRb.AddForce(Vector3.up * 400); // 400はジャンプ力

                // ジャンプ時にAudioSourceのPlay()メソッドを呼び出して音を鳴らす
            jumpSound.Play();
        }

           // 右矢印キーが押されたら右に移動
    if (Input.GetKey(KeyCode.RightArrow))
    {
        transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
    }
    // 左矢印キーが押されたら左に移動
    if (Input.GetKey(KeyCode.LeftArrow))
    {
        transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);
    }

    }
}
