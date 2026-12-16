using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TrainerUI : MonoBehaviour
{
    public SafetyTrainer trainer;
    public TMP_Text step, instruction, timer, mistakes, score;
    public Image stepTrack, stepFill;
    [Header("Shared warning and valve display")]
    public TMP_Text message;
    public Image valveFill;
    public GameObject whiteBackground;
    Color warningColor, stepColor, valveColor;
    int lastSecond = -1;
    bool showingWarning;

    void Reset()
    {
        trainer = FindAnyObjectByType<SafetyTrainer>();
        foreach (var label in GetComponentsInChildren<TMP_Text>(true))
        {
            string s = label.text.Trim().ToUpperInvariant();
            if (s.StartsWith("STEP")) step = label;
            else if (s.StartsWith("PICK UP")) instruction = label;
            else if (s.StartsWith("TIME")) timer = label;
            else if (s.StartsWith("MISTAKE")) mistakes = label;
            else if (s.StartsWith("SCORE")) score = label;
            else if (s.StartsWith("COMPLETE PREVIOUS")) message = label;
        }
        foreach (var image in GetComponentsInChildren<Image>(true))
        {
            if (step && image.transform.parent == step.transform.parent)
            {
                if (image.color.b < .5f) stepFill = image;
                else stepTrack = image;
            }
            else if (image.color.r > .65f && image.color.g > .5f && image.color.b < .4f)
                valveFill = image;
        }
    }

    void Awake()
    {
        if (!trainer || !step || !instruction || !timer || !mistakes || !score ||
            !stepTrack || !stepFill || !message || !valveFill)
        {
            Debug.LogError("TrainerUI: assign the missing Canvas fields.", this);
            enabled = false;
            return;
        }
        warningColor = message.color;
        stepColor = stepFill.color;
        valveColor = valveFill.color;
        Configure(stepFill);
        Configure(valveFill);
    }

    static void Configure(Image bar)
    {
        bar.type = Image.Type.Filled;
        bar.fillMethod = Image.FillMethod.Horizontal;
        bar.fillOrigin = (int)Image.OriginHorizontal.Left;
    }

    void OnEnable()
    {
        trainer.Changed += Refresh;
        Refresh();
    }
    void OnDisable()
    {
        if (trainer) trainer.Changed -= Refresh;
    }

    void Refresh()
    {
        int total = trainer.Total;
        step.text = $"STEP {Mathf.Min(total, trainer.Completed + 1):00}/{total:00}";
        instruction.text = trainer.Instruction;
        score.SetText("SCORE  :  {0}", trainer.Score);
        mistakes.SetText("MISTAKES  :  {0}", trainer.Mistakes);
        SetFill(stepFill, total > 0 ? (float)trainer.Completed / total : 0, stepColor);
        showingWarning = trainer.Warning != null;
        bool showValve = trainer.ShowValve && !showingWarning;
        bool visible = showValve || showingWarning;
        if (whiteBackground && whiteBackground != gameObject) whiteBackground.SetActive(visible);
        message.gameObject.SetActive(visible);
        valveFill.gameObject.SetActive(showValve);
        message.color = showValve ? Color.black : warningColor;
        message.text = trainer.Warning ?? (trainer.RotationProgress >= 1f ? "Valve complete" :
            trainer.Turning ? "Rotating valve" : "Hold to turn valve");
        SetFill(valveFill, trainer.RotationProgress, valveColor);
        UpdateClock();
    }

    static void SetFill(Image bar, float amount, Color original)
    {
        bar.fillAmount = Mathf.Clamp01(amount);
        bar.color = amount >= 1f ? new Color(0f, 1f, 0f, original.a) : original;
    }

    void UpdateClock()
    {
        int seconds = trainer.Seconds;
        if (lastSecond == seconds) return;
        lastSecond = seconds;
        timer.SetText("TIME  :  {0:00}:{1:00}", (float)(seconds / 60), (float)(seconds % 60));
    }

    void LateUpdate()
    {
        if (!trainer) return;
        UpdateClock();
        if (trainer.Turning) SetFill(valveFill, trainer.RotationProgress, valveColor);
        else if (showingWarning && trainer.Warning == null) Refresh();
    }
}


