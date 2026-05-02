public class Yaw
{
    const float kp = 0.5f; // ヨーイングの強さを調整する係数
    const float ki = 0.01f;
    const float kd = 0f;

    PID pid;

    public Yaw()
    {
        pid = new PID(kp, ki, kd);
    }

    // ドローンの回転動作ヨーを行うため
    // 目標となる角回転速度になるための、RPMの差分を返す
    public float GetRpmDiff(float targetAngularVelocity, float currentAngularVelocity)
    {
        return pid.Compute(targetAngularVelocity, currentAngularVelocity);
    }
}