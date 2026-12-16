using UnityEngine.XR.Interaction.Toolkit.Interactors;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public sealed class TrainerModeSwitch : MonoBehaviour
{
    public TrainerInput desktop;
    public GameObject xrRoot;
    public XRHelmetEquip equip;
    public Transform xrWearPoint;
    public Button toggle;
    public TMP_Text label;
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
        toggle.onClick.AddListener(Switch);
        desktop.modeButton = toggle.transform as RectTransform;
    }

    void OnEnable() => Trainer.Changed += UpdateHints;
    void OnDisable() => Trainer.Changed -= UpdateHints;

    void Update()
    {
        if (Keyboard.current?.f2Key.wasPressedThisFrame == true) Switch();
    }

    void Switch()
    {
        if (Trainer.InteractionBusy || grab.isSelected || equip.DropPending) return;
        bool worn = helmet.transform.parent == helmet.destination;
        xr = !xr;
        if (xr) desktop.gameObject.SetActive(false);
        else
        {
            equip.enabled = false;
            grab.enabled = false;
        }
        helmet.destination = xr ? xrWearPoint : desktopWearPoint;
        if (worn) helmet.Snap();
        xrRoot.SetActive(xr);
        if (xr)
        {
            equip.enabled = true;
            grab.enabled = Trainer.CanEquipHelmet && !worn;
        }
        else desktop.gameObject.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        label.text = xr ? "BACK TO DESKTOP" : "XR HELMET MODE";
        UpdateHints();
    }

    void UpdateHints()
    {
        if (!xr)
        {
            for (int i = 0; i < hints.Length; i++) hints[i].text = originalHints[i];
            return;
        }
        bool worn = helmet.transform.parent == xrWearPoint;
        hints[0].text = worn ? "Helmet equipped" : "T / Y  Select hand";
        hints[1].text = worn ? "Continue on desktop" : "Hold G + move to head";
        hints[2].text = "F2  Desktop";
    }
}
