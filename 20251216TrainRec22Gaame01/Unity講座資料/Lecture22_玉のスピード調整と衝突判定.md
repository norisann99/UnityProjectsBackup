# レクチャー22: 玉のスピード調整とEnemy衝突判定の設定方法

## 修正内容の説明

### 1. 玉のスピードを遅くする
`Tama.cs`に`public float speed = 0.1f;`を追加しました。

**Unityエディタでの設定:**
1. Tamaプレハブを選択
2. Inspectorで「Tama (Script)」コンポーネントを確認
3. 新しく表示された「Speed」フィールドで速度を調整
   - `0.1` = とても遅い
   - `0.5` = 普通
   - `1.0` = 元の速度
   - `2.0` = 2倍速

### 2. Enemy衝突判定の設定

玉がEnemyに当たった時に、両方のオブジェクトを破壊するようにしました。

**重要: Enemyにタグを設定する必要があります**

#### Enemyタグの設定手順:
1. Hierarchyで「Enemy」オブジェクトを選択
2. Inspectorの上部にある「Tag」ドロップダウンをクリック
3. 「Add Tag...」を選択
4. 「+」ボタンをクリック
5. 「New Tag Name」に`Enemy`と入力
6. 「Save」をクリック
7. 再度Enemyオブジェクトを選択
8. 「Tag」ドロップダウンから「Enemy」を選択

#### 衝突判定が動作するための条件:
- **Tamaプレハブ**に`Rigidbody`と`Collider`が必要
- **Enemyオブジェクト**に`Collider`が必要
- どちらかの`Rigidbody`の「Is Kinematic」がオフになっている必要があります

## 確認方法

### スピード調整の確認:
1. Tamaプレハブを選択
2. Inspectorで「Speed」を`0.1`に設定
3. ゲームを実行して玉の速度を確認
4. 見やすい速度になるまで調整

### 衝突判定の確認:
1. ゲームを実行
2. 玉を発射してEnemyに当てる
3. **玉とEnemyの両方が消えれば成功!**

## トラブルシューティング

### 玉がEnemyを貫通してしまう場合:
1. Tamaに`Rigidbody`が付いているか確認
2. Tamaに`Sphere Collider`が付いているか確認
3. Enemyに`Box Collider`または`Mesh Collider`が付いているか確認
4. Enemyのタグが正しく「Enemy」に設定されているか確認

### 玉が遅すぎる/速すぎる場合:
- Inspectorの「Speed」値を調整してください
  - 推奨値: `0.1`〜`0.5`の間で調整

## 追加の視覚効果(オプション)

「蜂の巣のようにくり抜く」効果は高度な技術ですが、以下の簡単な視覚効果も試せます:

### 1. Enemyの色を変える(破壊前):
```csharp
// Enemyの色を赤に変える
collision.gameObject.GetComponent<Renderer>().material.color = Color.red;
```

### 2. 少し待ってから破壊:
```csharp
Destroy(collision.gameObject, 0.5f); // 0.5秒後に破壊
```

これらを組み合わせると、当たった瞬間が分かりやすくなります!
