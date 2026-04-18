using UnityEngine;

public class BallLogic : MonoBehaviour
{
    [SerializeField] private float spawnRange = 10f; // 再配置する範囲

    // Unityの物理エンジンが衝突を検知した時に自動で呼ばれるコールバック
    private void OnCollisionEnter(Collision collision)
    {
        // 衝突した相手のタグが "Player" または "Drone"（設定した名前）か確認
        // 今回はドローン側にタグを設定するか、単純に何かに当たったら移動にする
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.name.Contains("Drone"))
        {
            Debug.Log("ドローンがヒット！再配置します。");
            Relocate();
        }
    }

    public void Relocate()
    {
        // 1. 新しいランダムな座標を計算
        float newX = Random.Range(-spawnRange, spawnRange);
        float newY = 1f;
        float newZ = Random.Range(-spawnRange, spawnRange);

        // 2. 座標を更新
        transform.position = new Vector3(newX, newY, newZ);

        // 3. 物理状態のリセット（これをしないと当たった時の勢いが残ったまま移動する）
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}