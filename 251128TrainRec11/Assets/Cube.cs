using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision) //ぶつかったら
    {
       Debug.Log("衝突しました！相手のタグ: " + collision.gameObject.tag);
     
        
         if (collision.gameObject.CompareTag("Player")) //ぶつかった相手のタグをチェックして、「Player」だったら
        {   

       Debug.Log("Playerタグを検出！Cubeを消します");
       Destroy(gameObject);
        } 
    
        // このゲームオブジェクトを消滅させる
    }
    
}
