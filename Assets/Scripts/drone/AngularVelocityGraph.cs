using UnityEngine;

public class AngularVelocityGraph : MonoBehaviour
{
    [SerializeField] DroneController drone;

    const int sampleCount = 200;
    const float titleH = 20f;
    const float labelH = 20f;
    const float padX = 5f;
    const float padY = 4f;

    static readonly float maxYaw = Mathf.PI * 1.5f;
    static readonly float maxAngle = Mathf.PI / 4f;

    readonly float[] yawCurrent = new float[sampleCount];
    readonly float[] yawTarget = new float[sampleCount];
    readonly float[] pitchCurrent = new float[sampleCount];
    readonly float[] pitchTarget = new float[sampleCount];
    readonly float[] rollCurrent = new float[sampleCount];
    readonly float[] rollTarget = new float[sampleCount];
    int head = 0;

    Rect yawRect = new Rect(10, 10, 310, 140);
    Rect pitchRect = new Rect(10, 160, 310, 140);
    Rect rollRect = new Rect(10, 310, 310, 140);

    static Material lineMaterial;
    static GUIStyle richLabel;

    void Update()
    {
        yawCurrent[head] = drone.CurrentAngularVelocity;
        yawTarget[head] = drone.targetAngularVelocity;
        pitchCurrent[head] = drone.CurrentPitchAngle;
        pitchTarget[head] = drone.targetPitchAngle;
        rollCurrent[head] = drone.CurrentRollAngle;
        rollTarget[head] = drone.targetRollAngle;
        head = (head + 1) % sampleCount;
    }

    void OnGUI()
    {
        richLabel ??= new GUIStyle(GUI.skin.label) { richText = true };

        yawRect = GUI.Window(0, yawRect, DrawYawWindow, "Yaw (rad/s)");
        pitchRect = GUI.Window(1, pitchRect, DrawPitchWindow, "Pitch (rad)");
        rollRect = GUI.Window(2, rollRect, DrawRollWindow, "Roll (rad)");

        if (Event.current.type != EventType.Repaint) return;

        EnsureMaterial();
        lineMaterial.SetPass(0);
        GL.PushMatrix();
        GL.LoadPixelMatrix();
        DrawWindowLines(yawRect, yawCurrent, yawTarget, maxYaw, Color.green);
        DrawWindowLines(pitchRect, pitchCurrent, pitchTarget, maxAngle, Color.cyan);
        DrawWindowLines(rollRect, rollCurrent, rollTarget, maxAngle, Color.yellow);
        GL.PopMatrix();
    }

    void DrawYawWindow(int id)
    {
        DrawValueLabel(yawRect,
            $"<color=white>target:{drone.targetAngularVelocity:F2}</color>  <color=lime>current:{drone.CurrentAngularVelocity:F2}</color>");
        GUI.DragWindow();
    }

    void DrawPitchWindow(int id)
    {
        DrawValueLabel(pitchRect,
            $"<color=white>target:{drone.targetPitchAngle:F2}</color>  <color=cyan>current:{drone.CurrentPitchAngle:F2}</color>");
        GUI.DragWindow();
    }

    void DrawRollWindow(int id)
    {
        DrawValueLabel(rollRect,
            $"<color=white>target:{drone.targetRollAngle:F2}</color>  <color=yellow>current:{drone.CurrentRollAngle:F2}</color>");
        GUI.DragWindow();
    }

    // ウィンドウ内座標はタイトルバー直下が y=0
    void DrawValueLabel(Rect wr, string text)
    {
        float contentH = wr.height - titleH;
        GUI.Label(new Rect(padX, contentH - labelH, wr.width - padX * 2, labelH), text, richLabel);
    }

    void DrawWindowLines(Rect wr, float[] current, float[] target, float maxVal, Color currentColor)
    {
        float cx = wr.x + padX;
        float cy = wr.y + titleH + padY;
        float cw = wr.width - padX * 2;
        float ch = wr.height - titleH - labelH - padY * 2;

        DrawHLine(cx, cy, cw, ch, 0f, maxVal, new Color(0.5f, 0.5f, 0.5f));
        DrawHLine(cx, cy, cw, ch, maxVal, maxVal, new Color(0.35f, 0.35f, 0.35f));
        DrawHLine(cx, cy, cw, ch, -maxVal, maxVal, new Color(0.35f, 0.35f, 0.35f));
        DrawLine(cx, cy, cw, ch, target, maxVal, Color.white);
        DrawLine(cx, cy, cw, ch, current, maxVal, currentColor);
    }

    void DrawLine(float cx, float cy, float cw, float ch, float[] samples, float maxVal, Color color)
    {
        GL.Begin(GL.LINE_STRIP);
        GL.Color(color);
        for (int i = 0; i < sampleCount; i++)
        {
            int idx = (head + i) % sampleCount;
            float x = cx + cw * i / (sampleCount - 1);
            float y = Screen.height - (cy + ch * 0.5f - samples[idx] / maxVal * ch * 0.5f);
            GL.Vertex3(x, y, 0f);
        }
        GL.End();
    }

    void DrawHLine(float cx, float cy, float cw, float ch, float value, float maxVal, Color color)
    {
        float y = Screen.height - (cy + ch * 0.5f - value / maxVal * ch * 0.5f);
        GL.Begin(GL.LINES);
        GL.Color(color);
        GL.Vertex3(cx, y, 0f);
        GL.Vertex3(cx + cw, y, 0f);
        GL.End();
    }

    static void EnsureMaterial()
    {
        if (lineMaterial != null) return;
        var shader = Shader.Find("Hidden/Internal-Colored");
        lineMaterial = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
        lineMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        lineMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        lineMaterial.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
        lineMaterial.SetInt("_ZWrite", 0);
    }
}
