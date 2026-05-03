using UnityEngine;

public class CameraMoveController : MonoBehaviour
{
    GameObject drone;
    // カメラとの距離
    Vector3 offset;

    void Start()
    {
        drone = GameObject.Find("Drone");
        if (drone == null)
        {
            Debug.LogError("ヒエラルキーに 'Drone' という名前のオブジェクトが見つかりません！");
        }

        offset = transform.position - drone.transform.position;
    }

    void LateUpdate()
    {
        transform.position = drone.transform.position + offset;
    }
}
