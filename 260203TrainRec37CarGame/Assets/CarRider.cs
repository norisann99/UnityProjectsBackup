using UnityEngine;

public class CarRider : MonoBehaviour
{
    [Header("Cameras")]
    [Tooltip("プレイヤーの後ろにあるメインカメラ")]
    public Camera playerCamera; 
    [Tooltip("車内に設置したカメラ")]
    public Camera carCamera;    

    [Header("References")]
    [Tooltip("プレイヤーのルートオブジェクト（Capsuleなど）")]
    public GameObject playerObject; 
    [Tooltip("車内の座席位置（空のオブジェクトで指定）")]
    public Transform seatPosition;  

    [Header("Driving Settings")]
    [Tooltip("車が前進・後退するスピード")]
    public float driveSpeed = 15f; 
    [Tooltip("ハンドルを切って曲がるスピード")]
    public float turnSpeed = 100f; 

    private bool isPlayerInside = false;

    void Start()
    {
        // 初期状態では車内カメラをオフにしておく
        if (carCamera != null)
        {
            carCamera.enabled = false;
        }
        else
        {
            Debug.LogWarning("carCameraがアサインされていません！");
        }
    }

    void Update()
    {
        // 車に乗っている時の処理
        if (isPlayerInside)
        {
            // --- 車の移動（ドライブ）ロジック ---
            // 垂直軸（W/Sキー、矢印上下）で前進・バック
            float move = Input.GetAxis("Vertical") * driveSpeed * Time.deltaTime;
            // 水平軸（A/Dキー、矢印左右）で回転
            float turn = Input.GetAxis("Horizontal") * turnSpeed * Time.deltaTime;

            // 前進・後退の移動
            transform.Translate(Vector3.forward * move);
            // 左右の回転（ハンドル操作）
            transform.Rotate(Vector3.up * turn);

            // --- 降りる処理 ---
            if (Input.GetKeyDown(KeyCode.E))
            {
                ExitCar();
            }
        }
    }

    // 車のトリガーコライダーに何かが入った時に呼ばれる
    private void OnTriggerEnter(Collider other)
    {
        // プレイヤーが近づいたら乗る
        // 注意：Playerオブジェクトのタグが "Player" に設定されている必要があります
        if (!isPlayerInside && other.CompareTag("Player"))
        {
            EnterCar();
        }
    }

    public void EnterCar()
    {
        isPlayerInside = true;

        // 1. カメラの切り替え
        if (playerCamera != null) playerCamera.enabled = false;
        if (carCamera != null) carCamera.enabled = true;

        // 2. プレイヤーの見た目（Renderer）を全て非表示にする
        // ロボットのような複雑なモデルでも確実に消えるようにRendererを使用
        Renderer[] renderers = playerObject.GetComponentsInChildren<Renderer>();
        foreach (var r in renderers)
        {
            r.enabled = false;
        }

        // 3. プレイヤーを座席に固定する
        if (seatPosition != null)
        {
            playerObject.transform.SetParent(seatPosition);
            playerObject.transform.localPosition = Vector3.zero;
            playerObject.transform.localRotation = Quaternion.identity;
        }

        // 4. 物理挙動と当たり判定を一時停止
        Rigidbody rb = playerObject.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        // キャラクターコントローラーをオフにする
        CharacterController cc = playerObject.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        // アニメーションをオフにする（運転中に足踏みするのを防ぐ）
        Animator anim = playerObject.GetComponent<Animator>();
        if (anim != null) anim.enabled = false;

        Debug.Log("車に乗りました！ 'E'キーで降ります。W/Sで移動、A/Dで旋回できます。");
    }

    public void ExitCar()
    {
        isPlayerInside = false;

        // 1. カメラを戻し、プレイヤーの見た目を再表示
        if (playerCamera != null) playerCamera.enabled = true;
        if (carCamera != null) carCamera.enabled = false;

        Renderer[] renderers = playerObject.GetComponentsInChildren<Renderer>();
        foreach (var r in renderers)
        {
            r.enabled = true;
        }

        // 2. プレイヤーを車から放す
        playerObject.transform.SetParent(null);
        
        // 車の斜め後ろ（荷台のあたり）に降りる位置を調整
        // transform.right * 2.0f (右に2m) - transform.forward * 3.0f (後ろに3m)
        playerObject.transform.position = transform.position - transform.forward * 3.5f + transform.right * 2.0f + Vector3.up * 0.5f;

        // 3. 物理挙動と当たり判定を再開
        Rigidbody rb = playerObject.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = false;

        CharacterController cc = playerObject.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = true;

        // アニメーションを再開
        Animator anim = playerObject.GetComponent<Animator>();
        if (anim != null) anim.enabled = true;

        Debug.Log("車から降りました！");
    }
}
