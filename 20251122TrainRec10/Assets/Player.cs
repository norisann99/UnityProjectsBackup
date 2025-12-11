using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public int power;
    Rigidbody playerRb;
       void Start()
    {

        Debug.Log("このスクリプトがついているのは: " + gameObject.name);
        
        playerRb = GetComponent<Rigidbody>();
       
    }

       void Update()
    {
        // 10字キーで動かす。
    // 十字キーで動かす
            if (Input.GetKey(KeyCode.RightArrow)) //右矢印キーが押されたら
            {
                playerRb.AddForce(Vector3.right);
                //右向きの力を加える
            }
            if (Input.GetKey(KeyCode.LeftArrow)) //左矢印キーが押されたら
            {
                playerRb.AddForce(Vector3.left);
                //左向きの力を加える
            }
            if (Input.GetKey(KeyCode.UpArrow)) //上矢印キーが押されたら
            {
                playerRb.AddForce(Vector3.forward);
                //前向きの力を加える
            }
            if (Input.GetKey(KeyCode.DownArrow)) //下矢印キーが押されたら
            {
                playerRb.AddForce(Vector3.back);
                //後ろ向きの力を加える
              }
            if (Input.GetKeyDown(KeyCode.Space)) //スペースキーが押されたら
        {
            playerRb.AddForce(Vector3.up * power);
            //上向きの力を加える
        } 
    }
}
