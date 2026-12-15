using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class TrainerInput : MonoBehaviour
{
    public SafetyTrainer trainer;
    public Transform orbitCenter;
    Plane plane;
    Vector3 offset;
    Camera view;
    void Awake() => view = GetComponent<Camera>();
    void OnDisable() { if (trainer) trainer.Release(); }
    void Update()
    {
        if (!trainer) return;
        if (Keyboard.current?.rKey.wasPressedThisFrame == true) { trainer.Restart(); return; }
        var mouse = Mouse.current;
        if (mouse == null) { trainer.Release(); return; }
        if (!mouse.leftButton.isPressed && !mouse.leftButton.wasPressedThisFrame)
        {
            trainer.Release();
            if (orbitCenter && mouse.rightButton.isPressed)
                transform.RotateAround(orbitCenter.position, Vector3.up, mouse.delta.ReadValue().x * .25f);
            return;
        }
        Ray ray = view.ScreenPointToRay(mouse.position.ReadValue());
        if (mouse.leftButton.wasPressedThisFrame && Physics.Raycast(ray, out var hit))
        {
            var item = hit.collider.GetComponentInParent<TrainerItem>();
            trainer.Press(item);
            if (trainer.Dragging)
            {
                plane = new Plane(Vector3.up, item.destination.position);
                offset = plane.Raycast(ray, out float d) ? Vector3.ProjectOnPlane(item.transform.position-ray.GetPoint(d),Vector3.up) : Vector3.zero;
            }
        }
        if (!trainer.Dragging) trainer.Hold(Vector3.zero, Time.deltaTime);
        else if (plane.Raycast(ray, out float distance)) trainer.Hold(ray.GetPoint(distance)+offset,Time.deltaTime);
        if (!mouse.leftButton.isPressed) trainer.Release();
    }
}
