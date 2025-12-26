using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // Enemyプレハブ（InspectorでEnemy.prefabをドラッグ&ドロップ）
    public GameObject enemyPrefab;
    
    // 各列の設定
    [Header("列の設定")]
    public int row1Count = 6;   // 1列目（手前）のエネミー数
    public int row2Count = 8;   // 2列目のエネミー数
    public int row3Count = 10;  // 3列目（奥）のエネミー数
    
    [Header("配置の設定")]
    public bool isPyramidShape = true; // コースのようなピラミッド型にするか
    public float row1Z = 10.0f;     // 1列目のZ座標（奥へ移動）
    public float row2Z = 13.0f;     // 2列目のZ座標
    public float row3Z = 16.0f;     // 3列目のZ座標
    public float spacing = 2.0f;    // エネミー同士の間隔を少し広げる
    public float yPosition = 0.5f;  // エネミーのY座標（高さ）
    
    // Start is called before the first frame update
    void Start()
    {
        // ゲーム開始時にエネミーを生成
        SpawnEnemies();
    }

    // エネミーを生成するメソッド
    void SpawnEnemies()
    {
        if (isPyramidShape)
        {
            // コースのようなピラミッド配置（1体、2体、3体...）
            SpawnRow(1, row1Z);
            SpawnRow(2, row2Z);
            SpawnRow(3, row3Z);
        }
        else
        {
            // 従来の設定数での配置
            SpawnRow(row1Count, row1Z);
            SpawnRow(row2Count, row2Z);
            SpawnRow(row3Count, row3Z);
        }
    }
    
    // 指定された数のエネミーを1列に配置するメソッド
    void SpawnRow(int count, float zPosition)
    {
        // 列の全体の幅を計算
        float totalWidth = (count - 1) * spacing;
        
        // 開始位置（中央揃えにするため）
        float startX = -totalWidth / 2.0f;
        
        // エネミーを1体ずつ生成
        for (int i = 0; i < count; i++)
        {
            // X座標を計算（等間隔に配置）
            float xPosition = startX + (i * spacing);
            
            // 生成位置を設定
            Vector3 spawnPosition = new Vector3(xPosition, yPosition, zPosition);
            
            // エネミーを生成
            GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            
            // 生成したエネミーに名前を付ける（デバッグ用）
            enemy.name = $"Enemy_Row{GetRowNumber(zPosition)}_#{i + 1}";
        }
    }
    
    // Z座標から列番号を取得（デバッグ用）
    int GetRowNumber(float z)
    {
        if (Mathf.Approximately(z, row1Z)) return 1;
        if (Mathf.Approximately(z, row2Z)) return 2;
        if (Mathf.Approximately(z, row3Z)) return 3;
        return 0;
    }
}
