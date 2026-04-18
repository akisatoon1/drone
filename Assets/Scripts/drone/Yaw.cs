public class Yaw
{
    const float coeff = 0.1f; // ヨーイングの強さを調整する係数

    // ドローンの回転動作ヨーを行うため
    // 目標となる角回転速度になるための、RPMの差分を返す
    public float GetRpmDiff(float targetAngularVelocity, float currentAngularVelocity)
    {
        PID pid = new PID();
        return pid.Compute(targetAngularVelocity, currentAngularVelocity, coeff);
    }
}