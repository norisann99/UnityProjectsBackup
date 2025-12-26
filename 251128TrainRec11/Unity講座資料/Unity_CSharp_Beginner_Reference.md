Unity C# 初心者向け攻略ガイド（コマンド図鑑）

「全体を見渡す地図を持とう」

オンラインコースで突然知らないコマンドが出てきて、「今どこで何をしているの？」と迷子になっていませんか？
暗闇で足元だけを照らすのではなく、このガイドを「Googleマップ」のように使って、全体像を確認してください。
「あ、今は地図のこの辺り（移動処理）をやっているんだな」と現在地がわかれば、安心して進めます。

==================================================

■ 1. 基本の「言葉」 (変数と型)
プログラムの世界でデータを扱うための「箱」です。

【 int 】 整数
例: 1, 2, 100 などの数（個数や得点）
コード: int score = 10;

【 float 】 小数
例: 1.5, 0.1, 3.14 などの細かい数（スピードや時間）
※最後に f をつけます
コード: float speed = 5.5f;

【 string 】 文字列
例: "Hello", "Player1" などの文字
※ "" で囲みます
コード: string name = "Hero";

【 bool 】 真偽
例: true (はい) か false (いいえ)（スイッチのオンオフ）
コード: bool isDead = false;

==================================================

■ 2. Unityの「生活リズム」 (ライフサイクル)
Unityが自動的に呼び出してくれる特別な関数です。

● void Start()
いつ？: ゲームが始まった瞬間（最初の1回だけ）。
何に使う？: 準備運動。体力の初期化や、アイテムの装備など。

● void Update()
いつ？: 毎フレーム（1秒間に60回くらいずっと）。
何に使う？: 常に監視すること。キー入力のチェックや、移動処理など。

==================================================

■ 3. 動きと場所 (Transform)
「どこにいるか」「どっちを向いているか」を扱います。

● transform.Translate(x, y, z);
意味: 「移動する」。
使い方: transform.Translate(0, 0, 0.1f); (Z方向に0.1ずつ進む)

● transform.Rotate(x, y, z);
意味: 「回転する」。
使い方: transform.Rotate(0, 90, 0); (Y軸を中心に90度回る)

● transform.position
意味: 「今の場所」。
使い方: transform.position = new Vector3(0, 5, 0); (強制的に座標(0,5,0)へワープさせる)

==================================================

■ 4. 操作する (Input)
プレイヤーからの合図を受け取ります。

● Input.GetKeyDown(KeyCode.Space)
意味: 「スペースキーが 押された瞬間」。
使い方: ジャンプなど、1回だけ反応してほしいとき。
if (Input.GetKeyDown(KeyCode.Space)) {
    // ジャンプする処理
}

● Input.GetAxis("Horizontal")
意味: 「横方向の入力値 (-1.0 〜 1.0)」。
使い方: 矢印キーやA/Dキー、ジョイスティックの傾き。
左 (-1) <--- 0 ---> 右 (+1)
float h = Input.GetAxis("Horizontal");

==================================================

■ 5. 物理法則 (Physics & Rigidbody)
重力や衝突判定を使いたいときに。

★ Rigidbodyをつける・つけないの法則
・動くもの（プレイヤー、ボール、敵） → つける（Use Gravity オン）
・動かされるもの（射的の景品、積み木） → つける（当たると動くため）
・絶対に動かないもの（壁、床、地面） → つけない（Colliderだけあればぶつかれる）


● GetComponent<Rigidbody>()
意味: 「このオブジェクトについている『Rigidbody（物理エンジン）』の機能を取ってくる」。
使い方: 最初に Start() で取得して、変数に入れておくことが多いです。
Rigidbody rb;
void Start() {
    rb = GetComponent<Rigidbody>();
}

● rb.AddForce(x, y, z, ForceMode.Impulse);
意味: 「力を加える（ドーンと押す）」。
使い方: ジャンプや発射など。
rb.AddForce(Vector3.up * 10, ForceMode.Impulse); (上にドーン！)

● OnCollisionEnter(Collision collision)
意味: 「カツン！と何かにぶつかったとき」。
使い方: 壁にぶつかった、床に着地したときなど。

● OnTriggerEnter(Collider other)
意味: 「すり抜けるエリアに入ったとき」。
使い方: コインを取った、ゴールゲートをくぐったときなど（「Is Trigger」にチェックが入っている場合）。

==================================================

■ 6. 生み出す・消す (Object Management)

● Instantiate(original, position, rotation);
意味: 「分身を作る（生成する）」。
使い方: 弾を発射したり、敵を出現させたり。
Instantiate(bulletPrefab, transform.position, transform.rotation);

● Destroy(gameObject);
意味: 「破壊する（消す）」。
使い方: 敵を倒したときや、取ったコインを消すとき。
Destroy(this.gameObject); (自分自身を消す)
Destroy(gameObject, 3.0f); (3秒後に消す)

==================================================

■ 7. 開発者の味方 (Debug)

● Debug.Log("メッセージ");
意味: 「コンソール画面に文字を出す」。
使い方: プログラムがそこまで動いているか確認したり、変数のあたいを見たり。
Debug.Log("ゲーム開始！");
Debug.Log("現在のスコア: " + score);

==================================================

困ったときは？
・大文字・小文字に注意: Start と start は別のものです。
・セミコロン忘れ: 行の最後に ; はありますか？
・全角スペース: コードの中に全角スペースが混ざっているとエラーになります。

==================================================

■ 8. メソッドと引数の基本（魔法の仕組み）

● メソッドとは？
意味: 「命令のかたまり」。ゲームで言う「魔法」のようなもの。
例:
  - Start() = ゲーム開始時に実行する魔法
  - Update() = 毎フレーム実行する魔法
  - Destroy() = オブジェクトを消す魔法

● 引数（ひきすう）とは？
意味: 「メソッド（魔法）に渡す材料や情報」。
例:
  - Destroy(gameObject); ← gameObjectが引数（「これを消して！」という情報）
  - Attack(enemy, 50); ← enemy（誰に）と 50（威力）が引数

【引数なしのメソッド】
void Start()  // 括弧は空っぽ = 何も情報をもらわない
{
    // ゲーム開始時に自動で実行される
}

【引数ありのメソッド】
void OnCollisionEnter(Collision collision)  // 衝突情報をもらう
{
    // collision変数を使って、ぶつかった相手の情報を取得できる
}

覚え方:
・メソッド = 魔法の名前
・引数 = 魔法を使う時に必要な情報（誰に？何を？）

==================================================

■ 9. 括弧の種類と意味

C#では3種類の括弧があり、それぞれ役割が違います。

● 丸括弧 ( )
役割: 「何かを入れる」（引数、条件など）
使い方:
  - メソッドの引数を囲む
    void Start()
    void OnCollisionEnter(Collision collision)
    Destroy(gameObject);
  
  - if文の条件を囲む
    if (collision.gameObject.CompareTag("Player"))

● 波括弧 { }
役割: 「範囲を示す」（ここからここまでが1つのまとまり）
使い方:
  - クラスの範囲
    public class Cube : MonoBehaviour
    {
        // クラスの中身
    }
  
  - メソッドの範囲
    void Start()
    {
        // メソッドの中身
    }
  
  - if文の範囲
    if (条件)
    {
        // 条件が真の時の処理
    }

重要: 波括弧は必ずペアになっていて、開いたら { 必ず閉じる } 必要があります！

● 角括弧 [ ]
役割: 配列や属性を示す
使い方:
  - 配列
    int[] numbers = {1, 2, 3};

==================================================

■ 10. タグを使った衝突判定

特定のオブジェクトとの衝突だけに反応させたいときに使います。

● CompareTag("タグ名")
意味: 「ぶつかった相手のタグをチェックする」。
使い方: 「Player」タグがついたオブジェクトとぶつかった時だけ反応させる。

【完全なコード例】
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    void Start()
    {
    }

    void Update()
    {
    }

    private void OnCollisionEnter(Collision collision) //ぶつかったら
    {
        if (collision.gameObject.CompareTag("Player")) //ぶつかった相手のタグをチェックして、「Player」だったら
        {
            Destroy(gameObject);
            // このゲームオブジェクトを消滅させる
        }
    }
}
```

【仕組みの説明】
1. OnCollisionEnter(Collision collision)
   → オブジェクトが何かにぶつかったときに自動的に呼ばれる

2. collision.gameObject.CompareTag("Player")
   → ぶつかった相手のタグが「Player」かどうかをチェック

3. Destroy(gameObject);
   → このスクリプトがついているゲームオブジェクト(Cube)を消滅させる

【Collisionの意味】
・Collision（大文字C）= データ型（クラス名）。Unityが用意している「衝突情報」を格納するクラス
・collision（小文字c）= 変数名。実際の衝突情報を入れる「箱」。好きな名前に変えられる（例: col, hit, other）

【よく使われる用語】
・Collision = 衝突
・Collider = コライダー（衝突判定の範囲）
・OnCollisionEnter = 衝突開始時（ぶつかった瞬間）
・OnCollisionStay = 衝突中（ぶつかっている間）
・OnCollisionExit = 衝突終了時（離れた瞬間）

==================================================

■ 11. 「コースのコードと自分の画面が違う？」と思った時のチェックリスト（暗黙のルール集）

初心者の方が一番迷うのが、「先生の画面と自分の画面で、コードの見た目が少し違うのにどちらも動く」という現象です。C#には「省略してもいいルール」がいくつかあります。

● Case 1:  `.ToString()` があるか、ないか
- **他者のコード:** `scoreText.text = "Score: " + score;` (省略形)
- **本コースのコード:** `scoreText.text = "Score: " + score.ToString();` (明示形)
- **解説:** 
    - C#には「文字 + 数値」と書くと自動で変換してくれる機能がありますが、**本講座では省略せず `.ToString()` と書くことを推奨しています。**
    - **理由:** 「数値を文字列に変換している」という意図が明確になり、初心者の方にとって読み間違いやバグを防ぎやすくなるからです。最近の現場でも「省略せずハッキリ書く」スタイルが好まれる傾向にあります。

● Case 2:  `f` がついているか、いないか
- **コード例:** `float speed = 5;` vs `float speed = 5.0f;`
- **解説:** 
    - 整数を float に入れる時は省略できますが、**「これは小数ですよ」と明示するために `.0f` まで書くのが丁寧な書き方です。**

● Case 3:  `private` と書いてあるか、何も書いていないか
- **コード例:** `void Start()` vs `private void Start()`
- **解説:** 
    - 省略しても `private` 扱いになりますが、**「このファイルの外からは触れない」というルールを明確にするために `private` と書くスタイルを採用しています。**

★ アドバイス：
「書かなくても動く」ではなく、「誰が読んでも意図が伝わる」ようにハッキリ書くのが、プロへの第一歩です！

==================================================
