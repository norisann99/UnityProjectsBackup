# Enemy スクリプト解説

## スクリプトの全文

```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
```

## スクリプトの概要

このスクリプトは**敵シリンダー(Enemy)**のためのコードです。ボール(弾)が当たると消える仕組みを実装しています。

---

## コードの構造と各メソッドの説明

### 1. **using ディレクティブ**
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
```
- Unityの機能を使うために必要な宣言部分

### 2. **クラス宣言**
```csharp
public class Enemy : MonoBehaviour
```
- `Enemy`という名前のクラスを定義
- `MonoBehaviour`を継承することでUnityのゲームオブジェクトにアタッチできる

### 3. **Start() メソッド**
```csharp
void Start()
{
    
}
```
- **最初のフレーム更新の前に1回だけ呼ばれる**
- 初期化処理を書く場所
- 現在は空(何も処理していない)

### 4. **Update() メソッド** ⭐重要⭐
```csharp
void Update()
{
    
}
```
- **毎フレーム1回呼ばれる**
- ゲームが動いている間、常に実行される処理を書く場所
- 現在は空(何も処理していない)

> [!IMPORTANT]
> **講師が強調していたポイント:**
> - **`Update()` メソッドの `{ }` (中括弧)の中に新しいコードを書く**
> - この `{ }` で囲まれた部分が、Update メソッドの**スコープ(範囲)**
> - `}` の**下**ではなく、`{ }` の**中**に書くことが重要

### 5. **OnCollisionEnter() メソッド** - 衝突判定

```csharp
private void OnCollisionEnter(Collision collision)
{
    Destroy(gameObject);
}
```

#### 📝 "Collision" が3回出てくる理由

このコードには **"Collision" という単語が2回**出てきます(見た目は似ていますが役割が違います):

```csharp
private void OnCollisionEnter(Collision collision)
                              ↑        ↑
                              1つ目    2つ目
```

| 出現箇所 | 種類 | 役割 | 説明 |
|---------|------|------|------|
| **OnCollision**Enter | メソッド名の一部 | 「衝突時に呼ばれる」という意味 | Unity が自動的に呼ぶ特別なメソッド名 |
| **Collision** collision | **データ型**(クラス名) | 衝突情報を格納する型 | クラス型 = 大文字で始まる |
| Collision **collision** | **変数名**(パラメータ) | 衝突の詳細データ | 変数名 = 小文字で始まる |

#### 🔍 詳しい解説

##### 1️⃣ OnCollision**Enter** - メソッド名
```csharp
OnCollisionEnter
```
- Unity が用意している**特別なメソッド名**
- 「衝突が始まった瞬間」に自動的に呼ばれる
- 名前を変えてはいけない(Unity が認識できなくなる)

##### 2️⃣ **Collision** collision - データ型
```csharp
(Collision collision)
 ↑
 これは「型」= どんな種類のデータか
```
- `Collision` は Unity が用意している**クラス(データ型)**
- 衝突に関する情報(どこにぶつかったか、何にぶつかったか等)を持っている
- **大文字で始まる** = クラス型の名前(後述の補足参照)

##### 3️⃣ Collision **collision** - 変数名
```csharp
(Collision collision)
           ↑
           これは「変数名」= データの入れ物の名前
```
- 実際の衝突情報が入っている**変数**
- この変数を使って「何にぶつかったか」などを調べられる
- **小文字で始まる** = 変数の名前
- 名前は自由に変えられる(例: `col`, `hit`, `other` など)

#### 💡 わかりやすい例え

```csharp
private void OnCollisionEnter(Collision collision)
                              ↑        ↑
                              型       変数名
```

これは以下と同じ構造:

##### 基本型(プリミティブ型)の例 - 小文字
```csharp
int number = 10;
↑   ↑
型  変数名

string name = "太郎";
↑      ↑
型     変数名

float speed = 5.5f;
↑     ↑
型    変数名

bool isActive = true;
↑    ↑
型   変数名
```

##### クラス型の例 - 大文字
```csharp
Collision collision = (衝突情報);
↑         ↑
型        変数名

GameObject player = (ゲームオブジェクト);
↑          ↑
型         変数名

Transform myTransform = (位置情報);
↑         ↑
型        変数名
```

> [!NOTE]
> **データ型の命名規則:**
> - **基本型(プリミティブ型)**: `int`, `string`, `float`, `bool` など → **小文字**
> - **クラス型**: `Collision`, `GameObject`, `Transform` など → **大文字**
> 
> `Collision` は Unity が作った**クラス**なので大文字で始まります。

#### 🎯 このメソッドの動作

- **何かが衝突した時に自動的に呼ばれる**
- `Destroy(gameObject);` で自分自身(この敵オブジェクト)を削除
- これにより、ボールが当たると敵が消える仕組みが実現される

#### 📚 補足: 衝突情報の使い方(発展)

もし「何にぶつかったか」を知りたい場合は、`collision` 変数を使います:

```csharp
private void OnCollisionEnter(Collision collision)
{
    // 衝突した相手の名前を取得
    string objectName = collision.gameObject.name;
    
    // ボールにぶつかった時だけ消える
    if (objectName == "Ball")
    {
        Destroy(gameObject);
    }
}
```

---

## 中括弧 `{ }` の重要性と書く位置

### 📍 講師の指示: `Update()` の `}` の**後**に書く

講師が強調していたのは:
> **`OnCollisionEnter()` メソッドは `Update()` の閉じ括弧 `}` の後に書く**

```csharp
void Update()
{
    // Update の中は空のまま
}
// ← ここに OnCollisionEnter を書く(Update の外)

private void OnCollisionEnter(Collision collision)
{
    Destroy(gameObject);
}
```

### 🤔 なぜ `Update()` の中に書かないのか?

#### ❌ Update の中に書いた場合(非効率)
```csharp
void Update()  // 毎フレーム(秒間60回)実行される
{
    // ここに衝突判定を書くと...
    // 毎フレーム衝突チェックが走る = 無駄な処理
}
```

#### ✅ Update の外に書いた場合(効率的)
```csharp
void Update()
{
    // 空のまま
}

private void OnCollisionEnter(Collision collision)  // 衝突した時だけ実行される
{
    Destroy(gameObject);
}
```

### 💡 重要なポイント

| 書く場所 | 実行タイミング | 効率性 |
|---------|--------------|--------|
| `Update()` の中 | **毎フレーム**(秒間約60回) | ❌ 無駄が多い |
| `Update()` の外 | **衝突した時だけ** | ✅ 必要な時だけ |

> [!IMPORTANT]
> **ボールが当たった時だけ消えればいい**ので、毎フレーム呼ばれる `Update()` の中に書く必要はありません。
> 
> `OnCollisionEnter()` は**衝突が発生した瞬間だけ**自動的に呼ばれる特別なメソッドなので、`Update()` の外に独立して書きます。

---

## 中括弧の役割

| 記号 | 名前 | 役割 |
|------|------|------|
| `{` | 開き中括弧 | メソッドやクラスの**始まり**を示す |
| `}` | 閉じ中括弧 | メソッドやクラスの**終わり**を示す |

- `{ }` で囲まれた部分が1つの**ブロック**
- そのブロック内に書かれたコードだけが、そのメソッドの一部として実行される

---

## このスクリプトの動作

1. **敵オブジェクトがシーンに存在**
2. **Start()** が最初に1回実行される(現在は何もしない)
3. **Update()** が毎フレーム実行される(現在は何もしない)
4. **ボールなどが衝突すると OnCollisionEnter() が呼ばれる**
5. **`Destroy(gameObject);` で敵が消える**

---

## まとめ

- このスクリプトは敵キャラクター用
- ボールが当たると `OnCollisionEnter()` が反応して敵を削除
- **講師の強調点**: 新しいコードは `Update()` の `{ }` の**中**に書く
- `}` の下に書くとエラーになるか、意図しない動作になる
