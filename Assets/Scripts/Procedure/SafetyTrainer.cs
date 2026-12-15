using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kind = TrainerItem.Kind;

public class SafetyTrainer : MonoBehaviour
{
    [System.Serializable] class Config { public Step[] steps; }
    [System.Serializable] class Step { public string id, action, description; public Target target; }
    [System.Serializable] class Target { public string rotationAxis, direction; public float degrees; }
    public TextAsset procedure;
    [Min(.01f)] public float snapRadius = .25f;
    Step[] steps;
    TrainerItem[] items;
    TrainerItem held;
    ValveSpinner wheel;
    int index, mistakes;
    float started, elapsed, warningUntil;
    string error, warning;
    bool moving, finished;
    public bool Dragging => held && held.action == Kind.position_workpiece;
    public string Display
    {
        get
        {
            if (error != null) return error;
            if (steps == null) return "Loading";
            float time = finished ? elapsed : Time.time - started;
            string stats = $"{time:F1}s    Mistakes {mistakes}    Score {Mathf.Max(0,100-10*mistakes)}/100";
            if (finished) return (mistakes == 0 ? "PASS" : "FAIL") + "\n" + stats;
            string prompt = index == steps.Length ? "Click Start" : $"{index+1}/{steps.Length}  {steps[index].description}";
            return prompt + $"\n{stats}    Wheel {wheel.Progress:P0}\n" + (Time.time < warningUntil ? warning : "");
        }
    }
    void Start()
    {
        items = FindObjectsByType<TrainerItem>(FindObjectsSortMode.None);
        Restart();
    }
    public void Restart()
    {
        StopAllCoroutines();
        held = null;
        moving = finished = false;
        index = mistakes = 0;
        started = Time.time;
        warningUntil = 0;
        foreach (var item in items) item.Restore();
        if (wheel) wheel.ResetRotation();
        error = "Check procedure.json. Expected four unique safety steps and a clockwise localY valve target.";
        steps = null;
        if (!procedure) return;
        try { steps = JsonUtility.FromJson<Config>(procedure.text)?.steps; }
        catch (System.ArgumentException) { return; }
        if (steps == null || steps.Length != 4) return;
        var ids = new HashSet<string>();
        var actions = new HashSet<string>();
        foreach (var s in steps)
        {
            if (s == null || string.IsNullOrWhiteSpace(s.id) || !ids.Add(s.id)
                || string.IsNullOrWhiteSpace(s.description) || !actions.Add(s.action)) return;
            if (s.action == "rotate_valve" && (s.target == null || !(s.target.degrees > 0)
                || float.IsInfinity(s.target.degrees) || s.target.rotationAxis != "localY"
                || s.target.direction != "clockwise")) return;
        }
        foreach (Kind k in System.Enum.GetValues(typeof(Kind)))
        {
            if (k != Kind.StartMachine && !actions.Contains(k.ToString())) return;
            error = $"Check scene assignment for {k}. Assign exactly one item.";
            var matches = System.Array.FindAll(items, x => x.action == k);
            if (matches.Length != 1) return;
            if (k == Kind.rotate_valve)
            {
                wheel = matches[0].GetComponent<ValveSpinner>();
                if (!wheel) return;
            }
            else if (k != Kind.StartMachine && !matches[0].destination) return;
        }
        error = null;
    }
    void Reject(string reason)
    {
        mistakes++;
        warning = reason;
        warningUntil = Time.time + 2;
    }
    public void Press(TrainerItem item)
    {
        if (!item || error != null || steps == null || finished || held) return;
        if (moving) { Reject("Wait for movement to finish."); return; }
        if (item.action == Kind.StartMachine)
        {
            if (index < steps.Length) { Reject("Start locked. Finish the checks first."); return; }
            finished = true;
            elapsed = Time.time - started;
            return;
        }
        if (index >= steps.Length || steps[index].action != item.action.ToString())
        {
            Reject("Wrong order or already completed.");
            return;
        }
        warningUntil = 0;
        if (item.action == Kind.rotate_valve || item.action == Kind.position_workpiece) held = item;
        else StartCoroutine(Move(item));
    }
    IEnumerator Move(TrainerItem item)
    {
        moving = true;
        var p = item.transform.position;
        var q = item.transform.rotation;
        for (float t = 0; t < 1; t += Time.deltaTime / .5f)
        {
            float u = Mathf.SmoothStep(0,1,t);
            item.transform.SetPositionAndRotation(Vector3.Lerp(p,item.destination.position,u),
                Quaternion.Slerp(q,item.destination.rotation,u));
            yield return null;
        }
        item.Snap();
        moving = false;
        index++;
    }
    public void Hold(Vector3 point, float seconds)
    {
        if (Dragging) held.transform.position = point;
        else if (held && wheel.Turn(steps[index].target.degrees, seconds))
        {
            held = null;
            index++;
        }
    }
    public void Release()
    {
        if (Dragging)
        {
            if (Vector3.Distance(held.transform.position,held.destination.position) <= snapRadius)
            {
                held.Snap();
                index++;
            }
            else { held.Restore(); Reject("Drop closer to the clamp."); }
        }
        held = null;
    }
}
