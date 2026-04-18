public class Pitch
{
    const float coeff = 0.1f; // ピッチの強さを調整する係数

    // ドローンの前後動作ピッチを行うため
    // 目標となる角度になるための、RPMの差分を返す
    public float GetRpmDiff(float targetAngular, float currentAngular)
    {
        PID pid = new PID();
        return pid.Compute(targetAngular, currentAngular, coeff);
    }
}