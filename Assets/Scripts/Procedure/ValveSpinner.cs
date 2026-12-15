using UnityEngine;

public class ValveSpinner : MonoBehaviour
{
    [Min(1)] public float speed = 90;
    public enum WheelAxis { LocalZ, LocalX, LocalY }
    public WheelAxis spindleAxis = WheelAxis.LocalZ;
    public bool reverse;
    Quaternion initial;
    float angle;
    public float Progress { get; private set; }
    void Awake() => initial = transform.localRotation;

    public bool Turn(float degrees, float seconds)
    {
        angle = Mathf.Min(degrees, angle + Mathf.Max(1, speed) * seconds);
        Vector3 axis = spindleAxis == WheelAxis.LocalZ ? Vector3.forward :
            spindleAxis == WheelAxis.LocalX ? Vector3.right : Vector3.up;
        transform.localRotation = initial * Quaternion.AngleAxis(reverse ? -angle : angle, axis);
        Progress = angle / degrees;
        return angle >= degrees;
    }

    public void ResetRotation()
    {
        angle = Progress = 0;
        transform.localRotation = initial;
    }
}
