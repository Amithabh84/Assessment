using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class TrainerInput : MonoBehaviour
{
    public SafetyTrainer trainer;
    public Transform orbitCenter;
    [System.NonSerialized] public RectTransform modeButton;
    Plane plane;
    Camera view;
    bool orbiting;
    void Awake() => view = GetComponent<Camera>();
    void OnDisable() { orbiting = false; if (trainer) trainer.Release(); }
    void Update()
    {
        if (!trainer) return;
        if (Keyboard.current?.rKey.wasPressedThisFrame == true) { orbiting = false; trainer.Restart(); return; }
        var mouse = Mouse.current;
        if (mouse == null) { OnDisable(); return; }
        if (!mouse.leftButton.isPressed && !mouse.leftButton.wasPressedThisFrame)
        {
            orbiting = false;
            if (mouse.leftButton.wasReleasedThisFrame)
            {
                Ray releaseRay = view.ScreenPointToRay(mouse.position.ReadValue());
                if (trainer.Dragging && plane.Raycast(releaseRay, out float drop))
                    trainer.Hold(releaseRay.GetPoint(drop), 0);
                trainer.Release();
            }
            return;
        }
        Ray ray = view.ScreenPointToRay(mouse.position.ReadValue());
        if (mouse.leftButton.wasPressedThisFrame)
        {
            if (modeButton && RectTransformUtility.RectangleContainsScreenPoint(modeButton, mouse.position.ReadValue())) return;
            var item = Physics.Raycast(ray, out var hit) ? hit.collider.GetComponentInParent<TrainerItem>() : null;
            orbiting = !item;
            if (orbiting) return;
            trainer.Press(item);
            if (trainer.Dragging)
            {
                plane = new Plane(Vector3.up, item.destination.position);
            }
        }
        if (orbiting)
        {
            if (orbitCenter) transform.RotateAround(orbitCenter.position, Vector3.up, mouse.delta.ReadValue().x * .25f);
            return;
        }
        if (!trainer.Dragging) trainer.Hold(Vector3.zero, Time.deltaTime);
        else if (plane.Raycast(ray, out float distance)) trainer.Hold(ray.GetPoint(distance),Time.deltaTime);
        if (!mouse.leftButton.isPressed) trainer.Release();
    }
}
