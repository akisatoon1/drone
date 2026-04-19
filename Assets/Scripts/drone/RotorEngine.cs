// RotorControllerから呼び出されることを想定していて、
// Init()の実行タイミングによっては予期せぬ挙動をするかもしれない。

using UnityEngine;

public class RotorEngine : MonoBehaviour
{
    // 回転方向（CW: 時計回り, CCW: 反時計回り）
    public enum RotationDirection { CW, CCW }
    RotationDirection rotationDirection;

    // Rotorの親GameObjectであるDroneのRigidbodyを取得するため
    Rigidbody DroneRb;

    // ローターにより発生する力に関する定数。ドローンの動きはすべてこれらの力によって決まる。
    // 推力とは、物体を前進させる力のこと。ドローンの場合、プロペラにより上向きの力が発生する。
    // トルクとは、回転を引き起こす力のこと。ドローンの場合、プロペラの回転によって逆回転のトルクが発生する。
    float thrustCoef; // 推力係数
    float torqueCoef; // トルク係数

    // ローターの最大回転数
    float maxRpm;

    // 目標回転数
    float targetRpm = 0f;


    // !!注意!! この関数を必ず最初に呼び出すこと
    // thrustCoef: 推力係数, torqueCoef: トルク係数, maxRpm: 最大回転数
    public void Init(float thrustCoef, float torqueCoef, float maxRpm, RotationDirection rotationDirection)
    {
        this.thrustCoef = thrustCoef;
        this.torqueCoef = torqueCoef;
        this.maxRpm = maxRpm;
        this.rotationDirection = rotationDirection;

        ValidateParam();
        Debug.Log("RotorEngineが初期化されました: " + gameObject.name);
    }

    // ローターの最大回転数を取得する
    public float GetMaxRpm()
    {
        return maxRpm;
    }

    // ローターの目標回転数を設定する
    public void SetRpm(float rpm)
    {
        ValidateRpm();
        targetRpm = rpm;
    }

    void Start()
    {
        DroneRb = GetComponentInParent<Rigidbody>() ?? throw new System.Exception("Rigidbody component not found in parent for " + gameObject.name);
    }

    /*
        バリデーション
    */

    void ValidateParam()
    {
        if (thrustCoef <= 0)
        {
            throw new System.Exception("Thrust coefficient must be greater than zero for " + gameObject.name);
        }
        if (torqueCoef <= 0)
        {
            throw new System.Exception("Torque coefficient must be greater than zero for " + gameObject.name);
        }
        if (maxRpm <= 0)
        {
            throw new System.Exception("Max RPM must be greater than zero for " + gameObject.name);
        }
        if (rotationDirection != RotationDirection.CW && rotationDirection != RotationDirection.CCW)
        {
            throw new System.Exception("Invalid rotation direction for " + gameObject.name);
        }
    }

    void ValidateRpm()
    {
        if (targetRpm < 0 || targetRpm > maxRpm)
        {
            throw new System.Exception("Rpm: " + targetRpm + ". Target RPM must be between 0 and " + maxRpm + " for " + gameObject.name);
        }
    }

    /*
        物理エンジンにより力を加える
    */

    void FixedUpdate()
    {
        AddThrust();
        AddTorque();
    }

    // 推力を加える
    // 推力は、物体を前進させる力のこと。ドローンの場合、プロペラにより上向きの力が発生する。
    void AddThrust()
    {
        DroneRb.AddForceAtPosition(transform.up * thrustCoef * Mathf.Pow(targetRpm, 2), transform.position);
    }

    // トルクを加える
    // トルクは、回転を引き起こす力のこと。ドローンの場合、プロペラの回転によって逆回転のトルクが発生する。
    void AddTorque()
    {
        float torqueDirection = (rotationDirection == RotationDirection.CW) ? 1f : -1f;
        DroneRb.AddTorque(transform.up * torqueCoef * targetRpm * torqueDirection);
    }
}