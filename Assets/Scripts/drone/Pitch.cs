public class Pitch
{
    const float kp = 0.63f;
    const float ki = 0f;

    const float kd = 0f;

    PID pid;

    public Pitch()
    {
        pid = new PID(kp, ki, kd);
    }

    // ドローンの前後動作ピッチを行うため
    // 目標となる角度になるための、RPMの差分を返す
    public float GetRpmDiff(float targetAngular, float currentAngular)
    {
        return pid.Compute(targetAngular, currentAngular);
    }
}