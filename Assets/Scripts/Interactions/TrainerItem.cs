using UnityEngine;

public class TrainerItem : MonoBehaviour
{
    public enum Kind { wear_helmet, position_workpiece, close_guard, rotate_valve, StartMachine }
    public Kind action;
    [Tooltip("Independent world pose for helmet, workpiece or guard")]
    public Transform destination;
    Vector3 home;
    Quaternion rotation;
    void Awake()
    {
        home = transform.position;
        rotation = transform.rotation;
    }
    public void Restore() => transform.SetPositionAndRotation(home, rotation);
    public void Snap() => transform.SetPositionAndRotation(destination.position, destination.rotation);
}
