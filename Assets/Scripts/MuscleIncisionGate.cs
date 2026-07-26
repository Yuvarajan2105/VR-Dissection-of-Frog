using UnityEngine;

/// <summary>
/// Keeps the Muscle Incision Trigger(s) hidden/disabled until the skin
/// incision has been performed. Watches an Animator bool parameter
/// (e.g. "SkinOpened") and activates the muscle triggers once it becomes true.
/// </summary>
public class MuscleIncisionGate : MonoBehaviour
{
    [Header("Skin Incision Signal")]
    [Tooltip("The Animator that plays the skin-incision animation (usually the Frog's Animator).")]
    [SerializeField] private Animator frogAnimator;

    [Tooltip("Name of the Animator STATE (not parameter) that the frog is in once the skin incision is done, e.g. \"Skin_Open\".")]
    [SerializeField] private string skinOpenedStateName = "Skin_Open";

    [Tooltip("Animator layer index to check the state on. Leave at 0 unless you use multiple layers.")]
    [SerializeField] private int animatorLayerIndex = 0;

    [Header("Muscle Incision Trigger(s)")]
    [Tooltip("The Muscle Incision Trigger GameObject(s) to hide until skin is opened. Drag in one or more.")]
    [SerializeField] private GameObject[] muscleIncisionTriggers;

    private bool _muscleTriggersUnlocked;

    private void Awake()
    {
        // Hide/disable all muscle incision triggers at the start.
        SetMuscleTriggersActive(false);
    }

    private void Update()
    {
        if (_muscleTriggersUnlocked)
            return;

        if (frogAnimator == null)
            return;

        AnimatorStateInfo currentState = frogAnimator.GetCurrentAnimatorStateInfo(animatorLayerIndex);
        if (currentState.IsName(skinOpenedStateName))
        {
            UnlockMuscleTriggers();
        }
    }

    /// <summary>
    /// Activates the muscle incision triggers. Safe to call multiple times.
    /// Can also be called directly (e.g. from an Animation Event) instead of
    /// relying on the Update() poll, if you prefer an event-driven approach later.
    /// </summary>
    public void UnlockMuscleTriggers()
    {
        if (_muscleTriggersUnlocked)
            return;

        _muscleTriggersUnlocked = true;
        SetMuscleTriggersActive(true);
    }

    private void SetMuscleTriggersActive(bool isActive)
    {
        if (muscleIncisionTriggers == null)
            return;

        foreach (GameObject triggerObj in muscleIncisionTriggers)
        {
            if (triggerObj != null)
                triggerObj.SetActive(isActive);
        }
    }
}