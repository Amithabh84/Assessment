using UnityEngine;

public class TrainerItem : MonoBehaviour
{
    public enum Kind { wear_helmet, position_workpiece, close_guard, rotate_valve, StartMachine }
    public Kind action;
    [Tooltip("Independent world pose for helmet, workpiece or guard")]
    public Transform destination;
    Transform parent;
    Vector3 home;
    Quaternion rotation;
    void Awake()
    {
        parent = transform.parent;
        home = transform.position;
        rotation = transform.rotation;
    }
    public void Restore()
    {
        if (transform.parent != parent) transform.SetParent(parent, true);
        transform.SetPositionAndRotation(home, rotation);
    }
    public void Snap()
    {
        transform.SetPositionAndRotation(destination.position, destination.rotation);
        if (action == Kind.wear_helmet) transform.SetParent(destination, true);
    }
}
