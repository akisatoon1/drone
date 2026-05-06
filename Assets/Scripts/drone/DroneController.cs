using UnityEngine;

public class DroneController : MonoBehaviour
{
    // スロットル: 0~1を指定
    // ドローンの推力を、最大出力に対する割合で指定する。
    public const float minThrottle = 0f;
    public const float maxThrottle = 1f;
    public float throttle = 0.5f;

    // 目標となる角回転速度（ヨーイングの速度）を指定する。単位はラジアン/秒。
    // プラスは上から見て時計回り、マイナスは反時計回り。
    public const float minAngularVelocity = -Mathf.PI * 1.5f; // -270度/秒
    public const float maxAngularVelocity = Mathf.PI * 1.5f;  // 270度/秒
    public float targetAngularVelocity = 0f;

    // 目標となるピッチ角度を指定する。単位はラジアン。
    // プラスは機首が上がる方向、マイナスは機首が下がる方向。
    public const float minPitchAngle = -Mathf.PI / 4; // -45度
    public const float maxPitchAngle = Mathf.PI / 4;  // 45度
    public float targetPitchAngle = 0f;

    // 目標となるロール角度を指定する。単位はラジアン。
    // プラスは右に傾く方向、マイナスは左に傾く方向。
    public const float minRollAngle = -Mathf.PI / 4; // -45度
    public const float maxRollAngle = Mathf.PI / 4;  // 45度
    public float targetRollAngle = 0f;

    // 4つのローターを制御するため
    RotorController rotorController;

    // ヨー角速度、ピッチ角度、ロール角度を制御するための
    // 回転数の差分を計算するクラス
    Yaw yaw;
    Pitch pitch;
    Roll roll;

    Table table = new Table();

    void OnEnable()
    {
        rotorController = new RotorController(transform);
        yaw = new Yaw();
        pitch = new Pitch();
        roll = new Roll();

        // CSV出力のため
        table.AddColumn("time");
        table.AddColumn("current");
        table.AddColumn("target");
    }

    // csvをファイルに書き込むため
    void OnDisable()
    {
        // CSV出力のため、テーブルの内容をCSVファイルに保存する
        string filePath = "data/pid.csv";
        table.Save(filePath);
        Debug.Log("PID data saved to: " + filePath);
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

        // PIDチューニングのため、PID制御のデータをCSVに保存する
        PIDData pitchData = new()
        {
            time = Time.time,
            current = CurrentPitchAngle,
            target = targetPitchAngle
        };
        AddCSVRow(table, pitchData);
    }

    /*
        ドローンの動き(ヨー, ピッチ, ロール)を制御するための計算を行う
        具体的には、それぞれの動きに必要なローターの回転数の差分を計算する。
    */

    // OnGUIで表示するため、現在のヨー角速度をプロパティとして公開する
    public float CurrentAngularVelocity { get; private set; }

    float GetYawRpmDiff()
    {
        CurrentAngularVelocity = transform.InverseTransformDirection(GetComponent<Rigidbody>().angularVelocity).y;
        return yaw.GetRpmDiff(targetAngularVelocity, CurrentAngularVelocity);
    }

    public float CurrentPitchAngle { get; private set; }

    float GetPitchRpmDiff()
    {
        CurrentPitchAngle = Mathf.Asin(transform.forward.y);
        return pitch.GetRpmDiff(targetPitchAngle, CurrentPitchAngle);
    }

    public float CurrentRollAngle { get; private set; }

    float GetRollRpmDiff()
    {
        CurrentRollAngle = -Mathf.Asin(transform.right.y); // right.yは右傾きで負になるため符号反転
        return roll.GetRpmDiff(targetRollAngle, CurrentRollAngle);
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

    struct PIDData
    {
        public float time;
        public float current;
        public float target;
    }

    void AddCSVRow(Table table, PIDData data)
    {
        TableRow newRow = new TableRow();
        newRow.SetFloat("time", data.time);
        newRow.SetFloat("current", data.current);
        newRow.SetFloat("target", data.target);
        table.AddRow(newRow);
    }
}