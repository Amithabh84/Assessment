using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable), typeof(TrainerItem))]
public sealed class XRHelmetEquip : MonoBehaviour
{
    public SafetyTrainer trainer;
    public Transform head;
    public float equipDistance = .42f;
    XRGrabInteractable grab;
    TrainerItem helmet;
    bool pending;
    public bool DropPending => pending;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        helmet = GetComponent<TrainerItem>();
    }

    void OnEnable()
    {
        grab.selectExited.AddListener(Dropped);
        trainer.Changed += Sync;
    }

    void OnDisable()
    {
        grab.selectExited.RemoveListener(Dropped);
        if (trainer) trainer.Changed -= Sync;
    }

    void Sync()
    {
        if (trainer.Completed == 0 && !pending) grab.enabled = true;
    }

    void Dropped(SelectExitEventArgs args)
    {
        if (args.isCanceled || pending || grab.isSelected || !head) return;
        pending = true;
        StartCoroutine(FinishDrop(Vector3.Distance(transform.position, head.position) <= equipDistance));
    }

    IEnumerator FinishDrop(bool close)
    {
        // Let the toolkit finish detaching before moving or reparenting.
        yield return null;
        pending = false;
        if (grab.isSelected) yield break;
        if (!close || !trainer.CanEquipHelmet)
        {
            helmet.Restore();
            yield break;
        }
        grab.enabled = false;
        trainer.Press(helmet, alreadyGrabbed: true);
    }
}
