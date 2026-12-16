using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(SafetyTrainer))]
public sealed class TrainerAudio : MonoBehaviour
{
    public AudioClip click, wrongChoice, stepComplete, taskComplete;
    public XRGrabInteractable xrHelmet;
    [Range(0, 1)] public float clickVolume = .35f;
    [Range(0, 1)] public float feedbackVolume = .8f;

    SafetyTrainer trainer;
    AudioSource clicks, feedback;

    AudioSource Channel()
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0;
        return source;
    }

    void Awake()
    {
        trainer = GetComponent<SafetyTrainer>();
        clicks = Channel();
        feedback = Channel();
    }

    void OnEnable()
    {
        trainer.Interacted += Click;
        trainer.Rejected += Wrong;
        trainer.StepCompleted += Step;
        trainer.TaskCompleted += Finish;
        trainer.Resetting += StopAll;
        if (xrHelmet) xrHelmet.selectEntered.AddListener(Grab);
    }

    void OnDisable()
    {
        trainer.Interacted -= Click;
        trainer.Rejected -= Wrong;
        trainer.StepCompleted -= Step;
        trainer.TaskCompleted -= Finish;
        trainer.Resetting -= StopAll;
        if (xrHelmet) xrHelmet.selectEntered.RemoveListener(Grab);
        StopAll();
    }

    void Grab(SelectEnterEventArgs args) => Click();
    void Click() => Play(clicks, click, clickVolume);
    void Wrong() => Play(feedback, wrongChoice, feedbackVolume);
    void Step() => Play(feedback, stepComplete, feedbackVolume);
    void Finish() => Play(feedback, taskComplete, feedbackVolume);

    static void Play(AudioSource source, AudioClip clip, float volume)
    {
        if (!clip || !source) return;
        source.Stop();
        source.clip = clip;
        source.volume = volume;
        source.Play();
    }

    void StopAll()
    {
        if (clicks) clicks.Stop();
        if (feedback) feedback.Stop();
    }
}
