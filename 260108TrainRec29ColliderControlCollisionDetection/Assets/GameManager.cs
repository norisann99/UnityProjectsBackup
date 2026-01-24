using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // 1. ゲームクリアの状態を管理するフラグ（最初は false）
    public bool gameClear = false;

    // 2. 表示したい UI（ゲームクリアテキスト）を Inspector から入れるための変数
    public GameObject clearText;

    void Start()
    {
        // 3. ゲーム開始時は、まずクリアテキストを隠しておく
        if (clearText != null)
        {
            clearText.SetActive(false);
        }
    }

    void Update()
    {
        // 4. ゲームクリア（gameClear）が true になったら UI を表示する
        if (gameClear == true)
        {
            // 5. テキストが設定されていて、まだ非表示（false）なら表示（true）に切り替える
            if (clearText != null && clearText.activeSelf == false)
            {
                clearText.SetActive(true);
            }
        }
    }
}
