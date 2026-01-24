using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemy;
    public GameObject enemyBlue;
    public GameObject enemyGreen;

    public float timeLimit = 1.0f;
    private float timer;
    private float posX;
    private float posZ;
    private Vector3 randomPos;
    private int randomNum;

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
        // Time.deltaTime : 前回からの経過時間

        if (timer > timeLimit)
        {
            timer = 0; // タイマーをリセット

            posX = Random.Range(-10, 10);
            posZ = Random.Range(-10, 10);
            randomPos = new Vector3(posX, 0.5f, posZ);

            // 0, 1, 2 の中からランダムに数字を1つ選ぶ
            randomNum = Random.Range(0, 3);

            if (randomNum == 0) // 0だったら
            {
                Debug.Log("通常のenemyを発生させる");
                Instantiate(enemy, randomPos, Quaternion.identity);
            }
            else if (randomNum == 1) // 1だったら
            {
                Debug.Log("enemyBlueを発生させる");
                Instantiate(enemyBlue, randomPos, Quaternion.identity);
            }
            else if (randomNum == 2) // 2だったら
            {
                Debug.Log("enemyGreenを発生させる");
                Instantiate(enemyGreen, randomPos, Quaternion.identity);
            }
        }
    }
}
