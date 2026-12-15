using UnityEngine;

[RequireComponent(typeof(SafetyTrainer))]
public class TrainerHUD : MonoBehaviour
{
    SafetyTrainer trainer;
    GUIStyle style;
    void Awake() => trainer = GetComponent<SafetyTrainer>();
    void OnGUI()
    {
        style ??= new GUIStyle(GUI.skin.box) { fontSize = 17, wordWrap = true, alignment = TextAnchor.MiddleLeft };
        GUI.Box(new Rect(12,12,Mathf.Min(680,Screen.width-24),120),
            trainer.Display + "\nLeft click / drag / hold     Right drag to orbit     R to reset", style);
    }
}
