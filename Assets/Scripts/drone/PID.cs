public class PID
{
    // PID制御の計算
    public float Compute(float target, float current, float kp)
    {
        // P制御のみ
        return (target - current) * kp;
    }
}