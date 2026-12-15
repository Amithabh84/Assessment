using UnityEngine;

public class ValveSpinner : MonoBehaviour
{
    [Min(1)] public float speed = 90;
    Quaternion initial;
    float angle;
    public float Progress { get; private set; }
    void Awake() => initial = transform.localRotation;

    public bool Turn(float degrees, float seconds)
    {
        angle = Mathf.Min(degrees, angle + Mathf.Max(1, speed) * seconds);
        transform.localRotation = initial * Quaternion.AngleAxis(angle, Vector3.up);
        Progress = angle / degrees;
        return angle >= degrees;
    }

    public void ResetRotation()
    {
        angle = Progress = 0;
        transform.localRotation = initial;
    }
}
