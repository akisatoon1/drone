using UnityEngine;

public class RotorController
{
    // ローターの配置
    // fl: 前左, fr: 前右, rl: 後左, rr: 後右
    RotorEngine fl;
    RotorEngine fr;
    RotorEngine rl;
    RotorEngine rr;

    public RotorController(Transform droneTransform)
    {
        fl = droneTransform.Find("RotorFL")?.GetComponent<RotorEngine>();
        fr = droneTransform.Find("RotorFR")?.GetComponent<RotorEngine>();
        rl = droneTransform.Find("RotorRL")?.GetComponent<RotorEngine>();
        rr = droneTransform.Find("RotorRR")?.GetComponent<RotorEngine>();

        ValidateRotors();
        InitRortors();
    }

    void ValidateRotors()
    {
        if (fl == null) throw new System.Exception("FL rotor is not assigned.");
        if (fr == null) throw new System.Exception("FR rotor is not assigned.");
        if (rl == null) throw new System.Exception("RL rotor is not assigned.");
        if (rr == null) throw new System.Exception("RR rotor is not assigned.");
    }

    const float thrustCoef = 0.1f;
    const float torqueCoef = 10f;
    const float maxRpm = 10f;

    void InitRortors()
    {
        fl.Init(thrustCoef, torqueCoef, maxRpm, RotorEngine.RotationDirection.CW);
        fr.Init(thrustCoef, torqueCoef, maxRpm, RotorEngine.RotationDirection.CCW);
        rl.Init(thrustCoef, torqueCoef, maxRpm, RotorEngine.RotationDirection.CCW);
        rr.Init(thrustCoef, torqueCoef, maxRpm, RotorEngine.RotationDirection.CW);
    }

    public float GetMaxRpm()
    {
        return maxRpm;
    }

    /*
        Rpmをセットする
    */

    public void SetFLRpm(float rpm)
    {
        SecureSetRpm(fl, rpm);
    }

    public void SetFRRpm(float rpm)
    {
        SecureSetRpm(fr, rpm);
    }

    public void SetRLRpm(float rpm)
    {
        SecureSetRpm(rl, rpm);
    }

    public void SetRRRpm(float rpm)
    {
        SecureSetRpm(rr, rpm);
    }

    void SecureSetRpm(RotorEngine rotor, float rpm)
    {
        if (rpm < 0)
        {
            rpm = 0;
            Debug.LogWarning("RPM: " + rpm + " is out of bounds. Setting to 0.");
        }
        else if (rpm > rotor.GetMaxRpm())
        {
            rpm = rotor.GetMaxRpm();
            Debug.LogWarning("RPM: " + rpm + " is out of bounds. Setting to max RPM.");
        }
        rotor.SetRpm(rpm);
    }
}