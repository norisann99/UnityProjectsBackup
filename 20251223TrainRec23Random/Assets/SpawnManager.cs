using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject cube;
    public float timeLimit = 1.0f;
    private float timer;
    private float posX;
    private float posZ;
    private Vector3 randomPos;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // 1秒ごとに発生させる
        // タイマー機能つくります！
        
        timer += Time.deltaTime;
        // Time.deltaTime : 前回からの経過時間 0.02秒前

        if (timer > timeLimit)
        {
            timer = 0; // タイマーをリセット

            posX = Random.Range(-10, 10);
            posZ = Random.Range(-10, 10);
            // posX posZ -5から5までの乱数を入力する
            // 乱数とはランダムな数字
            randomPos = new Vector3(posX, 0.5f, posZ);
            // randomPos に新しく Vector3 を作ってつっこみます

            Instantiate(cube, randomPos, Quaternion.identity);
        }
    }
}
