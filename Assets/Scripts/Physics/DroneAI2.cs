using UnityEngine;

public class DroneAI2 : MonoBehaviour
{
    [SerializeField] private Rigidbody targetRb;      // ボールのRigidbodyをアサイン
    [SerializeField] private float interceptTime = 2f; // T：何秒後に到達するか

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        if (targetRb == null)
        {
            Debug.LogError("ターゲットのRigidbodyがアサインされていません！");
        }
    }

    void FixedUpdate()
    {
        if (targetRb == null) return;

        // 1. ボールの現在の位置と速度を取得
        Vector3 targetPos = targetRb.position;
        Vector3 targetVel = targetRb.linearVelocity; // Unity 2023以降は linearVelocity

        // 2. ドローンの現在の位置と速度を取得
        Vector3 dronePos = transform.position;
        Vector3 droneVel = rb.linearVelocity;

        // 3. 相対位置と相対速度を計算
        Vector3 deltaR = targetPos - dronePos;
        Vector3 deltaV = targetVel - droneVel;

        // 4. 未来の予測地点に追いつくための加速度を計算
        // 公式: a = (2 / T²) * (Δr + Δv * T)
        Vector3 acceleration = (2f / (interceptTime * interceptTime)) * (deltaR + deltaV * interceptTime);

        rb.AddForce(acceleration, ForceMode.Acceleration);
    }
}
