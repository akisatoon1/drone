using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(DroneController))]
public class DroneInput : MonoBehaviour
{
    // Inspector で InputSystem_Actions.inputactions を割り当てる
    [SerializeField] InputActionAsset actions;

    // throttle のレート (1秒間にスティック最大入力で増減する量)
    [SerializeField] float throttleRate = 0.5f;

    DroneController drone;
    InputActionMap droneMap;
    InputAction throttleAction, yawAction, pitchAction, rollAction;

    void Awake()
    {
        drone = GetComponent<DroneController>();
        if (actions == null)
            throw new System.Exception("DroneInput: actions asset is not assigned.");
        droneMap = actions.FindActionMap("Drone", throwIfNotFound: true);
        throttleAction = droneMap.FindAction("Throttle", throwIfNotFound: true);
        yawAction = droneMap.FindAction("Yaw", throwIfNotFound: true);
        pitchAction = droneMap.FindAction("Pitch", throwIfNotFound: true);
        rollAction = droneMap.FindAction("Roll", throwIfNotFound: true);
    }

    void OnEnable() { droneMap.Enable(); }
    void OnDisable() { droneMap.Disable(); }

    void Update()
    {
        float dt = Time.deltaTime;

        // throttle: スティック入力を積分してクランプ
        drone.throttle = Mathf.Clamp(
            drone.throttle + throttleAction.ReadValue<float>() * throttleRate * dt,
            DroneController.minThrottle, DroneController.maxThrottle);

        // pitch/roll/yaw: 直接マッピング (FP誤差・デッドゾーン処理境界対策で防御的にクランプ)
        drone.targetAngularVelocity = Mathf.Clamp(
            ScaleStick(yawAction.ReadValue<float>(),
                       DroneController.minAngularVelocity, DroneController.maxAngularVelocity),
            DroneController.minAngularVelocity, DroneController.maxAngularVelocity);
        drone.targetPitchAngle = -Mathf.Clamp(
            ScaleStick(pitchAction.ReadValue<float>(),
                       DroneController.minPitchAngle, DroneController.maxPitchAngle),
            DroneController.minPitchAngle, DroneController.maxPitchAngle);
        drone.targetRollAngle = Mathf.Clamp(
            ScaleStick(rollAction.ReadValue<float>(),
                       DroneController.minRollAngle, DroneController.maxRollAngle),
            DroneController.minRollAngle, DroneController.maxRollAngle);
    }

    // スティック値 [-1,1] を [min, max] にスケール (符号別に係数選択)
    static float ScaleStick(float v, float min, float max)
    {
        return v >= 0f ? v * max : -v * min;
    }
}
