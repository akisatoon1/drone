// unityではプライマリコンストラクタは使えない

public class PID
{
    readonly float kp;
    readonly float ki;

    public PID(float kp, float ki)
    {
        this.kp = kp;
        this.ki = ki;
    }

    // PID制御の計算
    public float Compute(float target, float current)
    {
        // P制御のみ
        return PTerm(target, current) + ITerm(target, current);
    }

    float PTerm(float target, float current)
    {
        return (target - current) * kp;
    }

    float sum = 0f;

    float ITerm(float target, float current)
    {
        // 積分制御の計算
        sum += target - current;
        return sum * ki;
    }
}