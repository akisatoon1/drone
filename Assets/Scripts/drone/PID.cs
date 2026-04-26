public class PID
{
    float kp;

    public PID(float kp)
    {
        this.kp = kp;
    }

    // PID制御の計算
    public float Compute(float target, float current)
    {
        // P制御のみ
        return (target - current) * kp;
    }
}