using UnityEngine;

public class BallLogic2 : MonoBehaviour
{
    [SerializeField] private float spawnRange = 10f; // 再配置する範囲
    [SerializeField] private float minSpeed = 2f;    // 再出現時の最小速度
    [SerializeField] private float maxSpeed = 6f;    // 再出現時の最大速度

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

        // 2. 物理状態のリセット後、ランダムな水平速度を付与
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // 3. 座標を更新
        transform.position = new Vector3(newX, newY, newZ);

        // 4. ランダムな方向と速度を設定して動かす
        Vector3 randomDir = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)).normalized;
        float randomSpeed = Random.Range(minSpeed, maxSpeed);
        rb.linearVelocity = randomDir * randomSpeed;
    }
}
