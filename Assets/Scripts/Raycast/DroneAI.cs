using UnityEngine;

public class DroneAI : MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField] private float thrust = 100f;      // 前進する力
    [SerializeField] private float rotateSpeed = 50f; // 索敵時の回転速度
    [SerializeField] private float range = 100f;       // センサーの射程

    void Start() {
        rb = GetComponent<Rigidbody>();
        // 挙動を安定させる（Goの減衰処理のようなもの）
        rb.linearDamping = 1.5f; 
        rb.angularDamping = 1.5f;
        Debug.Log("初期化完了");
    }

    void FixedUpdate() {
        // 1. センサー放射（前方へ光線を飛ばす）
        RaycastHit hit;
        // transform.forward = ドローンの正面方向
        if (Physics.Raycast(transform.position, transform.forward, out hit, range)) {
            Debug.Log("センサーで物体検知");
            // 2. ボールを見つけた場合の処理
            if (hit.collider.CompareTag("Ball")) {
                rb.AddForce(transform.forward * thrust);
                Debug.Log("ボール発見！突進します。");
                return;
            }
        }

        // 3. 見つからない場合は旋回,直進して探す（索敵モード）
        rb.AddTorque(Vector3.up * rotateSpeed);


        // 安全装置：エリア外に出たら停止 or リセット
        float limit = 20f; // 10m四方の範囲
        if (Mathf.Abs(transform.position.x) > limit || 
            Mathf.Abs(transform.position.z) > limit || 
            transform.position.y > limit) 
        {
            // 勢いを殺す
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            
            // 原点付近に戻す
            transform.position = new Vector3(0, 1, 0);
            Debug.LogWarning("エリア外に出たため、ドローンをリセットしました");
        }
    }

    // デバッグ用にエディタ上でセンサーを見えるようにする
    void OnDrawGizmos() {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, transform.forward * range);
    }
}