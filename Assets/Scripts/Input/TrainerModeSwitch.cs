using UnityEngine.XR.Interaction.Toolkit.Interactors;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public sealed class TrainerModeSwitch : MonoBehaviour
{
    public TrainerInput desktop;
    public GameObject xrRoot;
    public XRHelmetEquip equip;
    public Transform xrWearPoint;
    public TMP_Text[] hints;
    string[] originalHints;
    TrainerItem helmet;
    XRGrabInteractable grab;
    Transform desktopWearPoint;
    bool xr;
    SafetyTrainer Trainer => desktop.trainer;

    void Awake()
    {
        // The overlay stays mouse-driven even while controllers grab 3D objects.
        foreach (var poke in xrRoot.GetComponentsInChildren<XRPokeInteractor>(true)) poke.enableUIInteraction = false;
        foreach (var ray in xrRoot.GetComponentsInChildren<XRRayInteractor>(true)) ray.enableUIInteraction = false;
        foreach (var hand in xrRoot.GetComponentsInChildren<NearFarInteractor>(true)) hand.enableUIInteraction = false;
        helmet = equip.GetComponent<TrainerItem>();
        grab = helmet.GetComponent<XRGrabInteractable>();
        desktopWearPoint = helmet.destination;
        originalHints = System.Array.ConvertAll(hints, t => t.text);
    }

    void OnEnable() => Trainer.Changed += FollowProcedure;
    void OnDisable() => Trainer.Changed -= FollowProcedure;
    void Start() => FollowProcedure();

    void FollowProcedure()
    {
        // Stay in XR throughout the equip animation. Only the completed step changes cameras.
        bool needsXR = Trainer.HelmetStep;
        if (xr == needsXR) return;
        xr = needsXR;
        if (xr)
        {
            desktop.gameObject.SetActive(false);
            helmet.destination = xrWearPoint;
            xrRoot.SetActive(true);
            equip.enabled = true;
            grab.enabled = true;
            hints[0].text = "T / Y  Select hand";
            hints[1].text = "Hold G to grab";
            hints[2].text = "Release near head";
        }
        else
        {
            equip.enabled = false;
            grab.enabled = false;
            bool worn = helmet.transform.parent == xrWearPoint;
            helmet.destination = desktopWearPoint;
            if (worn) helmet.Snap();
            xrRoot.SetActive(false);
            desktop.gameObject.SetActive(true);
            for (int i = 0; i < hints.Length; i++) hints[i].text = originalHints[i];
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
