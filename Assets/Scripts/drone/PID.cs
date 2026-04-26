public class PID(float kp)
{
    readonly float kp = kp;

    // PID制御の計算
    public float Compute(float target, float current)
    {
        // P制御のみ
        return (target - current) * kp;
    }
}