# C# の「クラス」とは? - 初心者向け解説

## 📚 「class」という英語の意味

### 英語の "class" の意味

**class** = **分類、種類、グループ、クラス(学級)**

日常生活での使い方:
- **学校のクラス** → 同じ特徴を持つ生徒のグループ
- **ファーストクラス** → 最上級の分類
- **車のクラス** → 軽自動車、普通車、大型車などの分類

### 🎯 プログラミングの「クラス」との関係

プログラミングの「クラス」も同じ意味です:

> **同じ種類のものを作るための「分類」や「設計図」**

#### 例: 車のクラス

```csharp
// 「車」という分類(クラス)を定義
public class Car
{
    public string name;      // 車名
    public string color;     // 色
    public int speed;        // 速度
    
    public void Drive()      // 運転する機能
    {
        Debug.Log(name + "が走ります");
    }
}

// この「車クラス」から、色々な車を作れる
Car toyota = new Car();
toyota.name = "プリウス";
toyota.color = "白";

Car honda = new Car();
honda.name = "フィット";
honda.color = "青";
```

**「車」という分類(クラス)から、具体的な車を何台でも作れる!**

これは学校のクラスで、「1年A組」という分類から、太郎さん、花子さん、次郎さんなど、色々な生徒がいるのと同じです。

---

## 🎯 あなたの観察は正しいです!

> 小文字で始まる型 → **単純な値の宣言**  
> 大文字で始まる型 → **複数の情報が入った箱**

まさにその通りです!

---

## 📦 クラスとは「設計図」または「複数の情報をまとめた箱」

### 基本型(プリミティブ型) - 小文字

**1つの値だけ**を入れる箱:

```csharp
int age = 25;           // 数字1つだけ
string name = "太郎";    // 文字列1つだけ
float speed = 5.5f;     // 小数1つだけ
bool isAlive = true;    // true/false だけ
```

これらは**シンプルな値**です。

---

### クラス型 - 大文字

**複数の情報をまとめた箱**:

```csharp
Collision collision = (衝突情報);
```

この `Collision` という箱の中には:
- どこにぶつかったか(位置)
- 何にぶつかったか(相手のオブジェクト)
- どのくらいの力でぶつかったか(衝撃)
- その他、衝突に関する様々な情報

など、**複数のデータがまとめて入っています**。

---

## 🏠 わかりやすい例え: 「人」クラス

### 基本型だけで表現すると...

```csharp
string personName = "太郎";
int personAge = 25;
float personHeight = 170.5f;
string personAddress = "東京都";
```

バラバラで管理が大変!😵

### クラスでまとめると...

```csharp
// Person というクラス(設計図)を作る
public class Person
{
    public string name;      // 名前
    public int age;          // 年齢
    public float height;     // 身長
    public string address;   // 住所
}

// 使う時
Person taro = new Person();
taro.name = "太郎";
taro.age = 25;
taro.height = 170.5f;
taro.address = "東京都";
```

**関連する情報を1つの箱にまとめられる!** 📦

---

## 🎮 Unity の例: GameObject クラス

```csharp
GameObject player = new GameObject();
```

この `GameObject` という箱の中には:
- `name` (オブジェクトの名前)
- `transform` (位置、回転、スケール)
- `tag` (タグ)
- `layer` (レイヤー)
- その他、ゲームオブジェクトに関する情報

など、**たくさんの情報と機能がまとめて入っています**。

---

## 💥 Collision クラスの中身

```csharp
private void OnCollisionEnter(Collision collision)
{
    // collision という箱の中には色々入っている
    
    // 何にぶつかったか?
    GameObject hitObject = collision.gameObject;
    
    // どこにぶつかったか?
    Vector3 hitPoint = collision.contacts[0].point;
    
    // どのくらいの力でぶつかったか?
    float impactForce = collision.impulse.magnitude;
}
```

`Collision` は**衝突に関する情報をまとめた箱(クラス)**です。

---

## 📊 比較表

| 種類 | 例 | 中身 | 用途 |
|------|-----|------|------|
| **基本型** | `int age = 25;` | **1つの値だけ** | シンプルなデータ |
| **クラス型** | `Collision collision` | **複数の情報** | 複雑なデータのまとまり |

---

## 🔑 クラスの3つの役割

### 1️⃣ データをまとめる(箱)
```csharp
Person taro;  // 名前、年齢、住所などをまとめて管理
```

### 2️⃣ 機能(メソッド)を持つ
```csharp
public class Person
{
    public string name;
    
    // 機能(メソッド)
    public void SayHello()
    {
        Debug.Log("こんにちは、" + name + "です");
    }
}

Person taro = new Person();
taro.name = "太郎";
taro.SayHello();  // "こんにちは、太郎です" と表示
```

### 3️⃣ 設計図として使える
```csharp
Person taro = new Person();   // 太郎さんを作る
Person hanako = new Person(); // 花子さんを作る
Person jiro = new Person();   // 次郎さんを作る

// 同じ Person クラスから、何人でも作れる!
```

---

## 💡 まとめ

| 用語 | 意味 | 例 |
|------|------|-----|
| **基本型** | 1つの値だけ入る箱 | `int`, `string`, `float`, `bool` |
| **クラス** | 複数の情報と機能をまとめた設計図 | `Collision`, `GameObject`, `Person` |
| **変数** | データを入れる箱の名前 | `collision`, `player`, `taro` |

---

## 🎯 あなたの理解は正しい!

> 「小文字の型 = 単純な宣言」  
> 「大文字の型 = 複数の情報が入った箱」

**まさにその通りです!**

クラスは**関連する情報と機能をまとめて管理するための仕組み**です。

---

## 📚 Enemy スクリプトで見ると...

```csharp
public class Enemy : MonoBehaviour  // Enemy というクラスを定義
{
    // この中に Enemy に関する情報と機能をまとめる
    
    void Start() { }
    void Update() { }
    
    private void OnCollisionEnter(Collision collision)
    {
        // collision は Collision クラスの変数
        // 衝突情報がまとめて入っている
        Destroy(gameObject);
    }
}
```

`Enemy` 自体もクラスで、敵キャラクターに関する情報と機能をまとめています!
