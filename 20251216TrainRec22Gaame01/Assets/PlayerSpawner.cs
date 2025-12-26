using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    // Playerプレハブ（InspectorでPlayerをドラッグ&ドロップ）
    public GameObject playerPrefab;
    
    [Header("編隊設定")]
    public float sideOffset = 1.5f;      // 左右のPlayerのX方向の距離
    public float backOffset = -1.0f;     // 左右のPlayerのZ方向の距離（後ろ）
    public float yPosition = 0.5f;       // Y座標（高さ）
    
    [Header("中央Playerの初期位置")]
    public float centerX = 0.0f;
    public float centerZ = -15.0f;  // ステージの手前端に配置
    
    // 中央のPlayer（操作可能）
    private GameObject centerPlayer;
    
    // 左右のPlayer（追随）
    private GameObject leftWingman;
    private GameObject rightWingman;
    
    // Start is called before the first frame update
    void Start()
    {
        SpawnPlayers();
    }

    // 味方を三角形編隊で生成
    void SpawnPlayers()
    {
        // 1. 中央のPlayer（操作可能）
        Vector3 centerPosition = new Vector3(centerX, yPosition, centerZ);
        centerPlayer = Instantiate(playerPrefab, centerPosition, Quaternion.identity);
        centerPlayer.name = "Player_Center (Controllable)";
        
        Player centerScript = centerPlayer.GetComponent<Player>();
        if (centerScript != null)
        {
            centerScript.isControllable = true;
        }
        
        // 中央のPlayerのTamaを取得（左右のWingmanにも設定するため）
        GameObject tamaToUse = null;
        if (centerScript != null)
        {
            tamaToUse = centerScript.tama;
        }
        
        // 2. 左のWingman（追随）
        Vector3 leftPosition = new Vector3(centerX - sideOffset, yPosition, centerZ + backOffset);
        leftWingman = Instantiate(playerPrefab, leftPosition, Quaternion.identity);
        leftWingman.name = "Player_Left (Wingman)";
        
        Player leftScript = leftWingman.GetComponent<Player>();
        if (leftScript != null)
        {
            leftScript.isControllable = false;
            // 中央のPlayerと同じTamaを設定
            leftScript.tama = tamaToUse;
        }
        
        // WingmanControllerを追加（中央に追随）
        WingmanController leftController = leftWingman.AddComponent<WingmanController>();
        leftController.leader = centerPlayer.transform;
        leftController.offsetX = -sideOffset;
        leftController.offsetZ = backOffset;
        
        // 3. 右のWingman（追随）
        Vector3 rightPosition = new Vector3(centerX + sideOffset, yPosition, centerZ + backOffset);
        rightWingman = Instantiate(playerPrefab, rightPosition, Quaternion.identity);
        rightWingman.name = "Player_Right (Wingman)";
        
        Player rightScript = rightWingman.GetComponent<Player>();
        if (rightScript != null)
        {
            rightScript.isControllable = false;
            // 中央のPlayerと同じTamaを設定
            rightScript.tama = tamaToUse;
        }
        
        // WingmanControllerを追加（中央に追随）
        WingmanController rightController = rightWingman.AddComponent<WingmanController>();
        rightController.leader = centerPlayer.transform;
        rightController.offsetX = sideOffset;
        rightController.offsetZ = backOffset;
        
        Debug.Log("編隊生成完了: 中央1人 + 左右2人");
    }
    
    // 中央のPlayerを取得（他のスクリプトから使える）
    public GameObject GetCenterPlayer()
    {
        return centerPlayer;
    }
}
