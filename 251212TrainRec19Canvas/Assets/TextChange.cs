using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

//usingとは、Unityにはじめ登録されている機能を呼び出しますという意味です。


public class TextChange : MonoBehaviour
{
    private int score;


    TextMeshProUGUI messageText;
    TextMeshProUGUI scoreText;
    void Start()
    {
        messageText = GameObject.Find("Text (TMP)").GetComponent<TextMeshProUGUI>();
      scoreText = GameObject.Find("Score").GetComponent<TextMeshProUGUI>();

    }

    // Update is called once per frame
    void Update()
    {
       if(Input.GetKeyDown(KeyCode.Space))
        {
            messageText.text = "Hello, World!";
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            score++;
            Debug.Log(score);
            scoreText.text = "score : " + score;
        }

    }
}
