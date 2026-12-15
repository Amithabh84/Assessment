using UnityEngine;

[RequireComponent(typeof(SafetyTrainer))]
public class TrainerHUD : MonoBehaviour
{
    SafetyTrainer trainer;
    GUIStyle style;
    readonly GUIContent content = new GUIContent();
    string previous;
    void Awake()
    {
        useGUILayout = false;
        trainer = GetComponent<SafetyTrainer>();
    }
    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint) return;
        string current = trainer.Display;
        if (previous != current)
        {
            previous = current;
            content.text = current + "\nLeft click / drag / hold     Left drag background to orbit     R to reset";
        }
        style ??= new GUIStyle(GUI.skin.box) { fontSize = 17, wordWrap = true, alignment = TextAnchor.MiddleLeft };
        style.Draw(new Rect(12,12,Mathf.Min(680,Screen.width-24),120),
            content, false, false, false, false);
    }
}
