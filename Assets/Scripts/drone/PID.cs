// unityではプライマリコンストラクタは使えない

public class PID
{
    readonly float kp;
    readonly float ki;
    readonly float kd;

    public PID(float kp, float ki, float kd)
    {
        this.kp = kp;
        this.ki = ki;
        this.kd = kd;
    }

    // PID制御の計算
    public float Compute(float target, float current)
    {
        // P制御のみ
        return PTerm(target, current) + ITerm(target, current) + DTerm(target, current);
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

    float preError;

    float DTerm(float target, float current)
    {
        // 微分制御の計算
        float error = target - current;
        if (float.IsNaN(preError))
        {
            preError = error;
            return 0f;
        }
        float derivative = error - preError;
        preError = error;
        return derivative * kd;
    }
}