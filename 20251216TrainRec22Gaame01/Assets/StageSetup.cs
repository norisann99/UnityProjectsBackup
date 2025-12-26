using UnityEngine;

public class StageSetup : MonoBehaviour
{
    [Header("ステージサイズ")]
    public float stageWidth = 40f;
    public float stageLength = 40f;

    [Header("配置設定")]
    public float playerZ = -15f;
    public float enemyStartRowZ = 10f;

    void Start()
    {
        ApplyFullSetup();
    }

    // Unityエディタのインスペクターで右クリックして実行も可能
    [ContextMenu("Apply Full Setup")]
    public void ApplyFullSetup()
    {
        // 1. 地面 (Plane) の調整
        GameObject plane = GameObject.Find("Plane");
        if (plane != null)
        {
            plane.transform.position = Vector3.zero;
            plane.transform.localScale = new Vector3(stageWidth / 10f, 1, stageLength / 10f);
        }

        // 2. 壁の調整
        string[] wallNames = { "Wall", "Wall (1)", "Wall (2)", "Wall (3)" };
        float halfW = stageWidth / 2f;
        float halfL = stageLength / 2f;
        
        for (int i = 0; i < wallNames.Length; i++)
        {
            GameObject wall = GameObject.Find(wallNames[i]);
            if (wall != null)
            {
                // 壁の回転を真っ直ぐにリセット（これが重要！）
                wall.transform.rotation = Quaternion.identity;

                if (i == 0) { wall.transform.position = new Vector3(0, 1, halfL); wall.transform.localScale = new Vector3(stageWidth, 2, 1); }
                if (i == 1) { wall.transform.position = new Vector3(0, 1, -halfL); wall.transform.localScale = new Vector3(stageWidth, 2, 1); }
                if (i == 2) { wall.transform.position = new Vector3(-halfW, 1, 0); wall.transform.localScale = new Vector3(1, 2, stageLength); }
                if (i == 3) { wall.transform.position = new Vector3(halfW, 1, 0); wall.transform.localScale = new Vector3(1, 2, stageLength); }
            }
        }

        // 3. Spawnerの位置と設定を強制書き換え
        PlayerSpawner pSpawner = Object.FindAnyObjectByType<PlayerSpawner>();
        if (pSpawner != null)
        {
            pSpawner.centerZ = playerZ;
            Debug.Log("PlayerSpawnerの位置をリセットしました。");
        }

        EnemySpawner eSpawner = Object.FindAnyObjectByType<EnemySpawner>();
        if (eSpawner != null)
        {
            eSpawner.row1Z = enemyStartRowZ;
            eSpawner.row2Z = enemyStartRowZ + 3f;
            eSpawner.row3Z = enemyStartRowZ + 6f;
            // eSpawner.isPyramidShape = false; // 大軍にしたい場合はここをfalseに
            Debug.Log("EnemySpawnerの位置をリセットしました。");
        }

        /* 4. カメラもコースっぽく調整（もし自動で上書きされたくない場合はここをコメントアウトします）
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.transform.position = new Vector3(0, 25, -5);
            mainCam.transform.rotation = Quaternion.Euler(70, 0, 0);
        }
        */

        Debug.Log("全てのセットアップが完了しました！再生してみてください。");
    }
}
