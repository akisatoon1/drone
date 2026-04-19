using UnityEngine;

public class DroneController : MonoBehaviour
{
    // スロットル: 0~1を指定
    // ドローンの推力を、最大出力に対する割合で指定する。
    const float minThrottle = 0f;
    const float maxThrottle = 1f;
    public float throttle = 0.5f;

    // 目標となる角回転速度（ヨーイングの速度）を指定する。単位はラジアン/秒。
    // プラスは上から見て時計回り、マイナスは反時計回り。
    const float minAngularVelocity = -Mathf.PI * 1.5f; // -270度/秒
    const float maxAngularVelocity = Mathf.PI * 1.5f;  // 270度/秒
    public float targetAngularVelocity = 0f;

    // 目標となるピッチ角度を指定する。単位はラジアン。
    // プラスは機首が上がる方向、マイナスは機首が下がる方向。
    const float minPitchAngle = -Mathf.PI / 4; // -45度
    const float maxPitchAngle = Mathf.PI / 4;  // 45度
    public float targetPitchAngle = 0f;

    // 目標となるロール角度を指定する。単位はラジアン。
    // プラスは右に傾く方向、マイナスは左に傾く方向。
    const float minRollAngle = -Mathf.PI / 4; // -45度
    const float maxRollAngle = Mathf.PI / 4;  // 45度
    public float targetRollAngle = 0f;

    // 4つのローターを制御するため
    RotorController rotorController;

    void Start()
    {
        rotorController = new RotorController(transform) ?? throw new System.Exception("Failed to initialize RotorController.");
    }

    void FixedUpdate()
    {
        ValidateThrottle();
        ValidateAngularVelocity();
        ValidatePitchAngle();
        ValidateRollAngle();

        float rpm = throttle * rotorController.GetMaxRpm();
        float yawRpmDiff = GetYawRpmDiff();
        float pitchRpmDiff = GetPitchRpmDiff();
        float rollRpmDiff = GetRollRpmDiff();

        rotorController.SetFLRpm(rpm + yawRpmDiff + pitchRpmDiff + rollRpmDiff);
        rotorController.SetFRRpm(rpm - yawRpmDiff + pitchRpmDiff - rollRpmDiff);
        rotorController.SetRLRpm(rpm - yawRpmDiff - pitchRpmDiff + rollRpmDiff);
        rotorController.SetRRRpm(rpm + yawRpmDiff - pitchRpmDiff - rollRpmDiff);

        // デバッグ用: 各動きに必要な回転数のスロットル差分を表示する。
        Debug.Log(yawRpmDiff / rotorController.GetMaxRpm() + ", " + pitchRpmDiff / rotorController.GetMaxRpm() + ", " + rollRpmDiff / rotorController.GetMaxRpm());
    }

    /*
        ドローンの動き(ヨー, ピッチ, ロール)を制御するための計算を行う
        具体的には、それぞれの動きに必要なローターの回転数の差分を計算する。
    */

    float GetYawRpmDiff()
    {
        float currentAngularVelocity = transform.InverseTransformDirection(GetComponent<Rigidbody>().angularVelocity).y;
        Yaw yawController = new Yaw();
        return yawController.GetRpmDiff(targetAngularVelocity, currentAngularVelocity);
    }

    float GetPitchRpmDiff()
    {
        float y = transform.forward.y;
        float pitchAngle = Mathf.Asin(y);
        Pitch pitchController = new Pitch();
        return pitchController.GetRpmDiff(targetPitchAngle, pitchAngle);
    }

    float GetRollRpmDiff()
    {
        float y = transform.right.y;
        float rollAngle = Mathf.Asin(y);
        Roll rollController = new Roll();
        return rollController.GetRpmDiff(targetRollAngle, rollAngle);
    }

    /*
        物理エンジン計算に必要な値を検証するため
        throttle, targetAngularVelocity, targetPitchAngle, targetRollAngleの値が、それぞれの定数で定められた範囲内にあるかを確認する。
    */

    void ValidateThrottle()
    {
        if (throttle < minThrottle || throttle > maxThrottle)
        {
            throw new System.Exception("Throttle must be between " + minThrottle + " and " + maxThrottle + ". Current value: " + throttle);
        }
    }

    void ValidateAngularVelocity()
    {
        if (targetAngularVelocity < minAngularVelocity || targetAngularVelocity > maxAngularVelocity)
        {
            throw new System.Exception("Target angular velocity must be between " + minAngularVelocity + " and " + maxAngularVelocity + ". Current value: " + targetAngularVelocity);
        }
    }

    void ValidatePitchAngle()
    {
        if (targetPitchAngle < minPitchAngle || targetPitchAngle > maxPitchAngle)
        {
            throw new System.Exception("Target pitch angle must be between " + minPitchAngle + " and " + maxPitchAngle + ". Current value: " + targetPitchAngle);
        }
    }

    void ValidateRollAngle()
    {
        if (targetRollAngle < minRollAngle || targetRollAngle > maxRollAngle)
        {
            throw new System.Exception("Target roll angle must be between " + minRollAngle + " and " + maxRollAngle + ". Current value: " + targetRollAngle);
        }
    }
}