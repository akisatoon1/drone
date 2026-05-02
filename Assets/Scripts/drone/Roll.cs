public class Roll
{
    const float kp = 23f;
    const float ki = 0f;
    const float kd = 200f;
    PID pid;

    public Roll()
    {
        pid = new PID(kp, ki, kd);
    }

    // ドローンの左右動作ロールを行うため
    // 目標となる角度になるための、RPMの差分を返す
    public float GetRpmDiff(float targetAngular, float currentAngular)
    {
        return pid.Compute(targetAngular, currentAngular);
    }
}