using UnityEngine;

public class IncisionGuideController : MonoBehaviour
{
    [Header("Glow Settings")]
    public Material guideMaterial;
    public Color emissionColor = Color.green;
    public float glowSpeed = 2f;
    public float minEmission = 0.5f;
    public float maxEmission = 3f;

    [Header("Pulse Settings")]
    public float pulseSpeed = 2f;
    public float pulseAmount = 0.05f;

    private Vector3 originalScale;

    private void Start()
    {
        originalScale = transform.localScale;

        if (guideMaterial != null)
        {
            guideMaterial.EnableKeyword("_EMISSION");
        }
    }

    private void Update()
    {
        // Glow Effect
        if (guideMaterial != null)
        {
            float emission = Mathf.Lerp(minEmission, maxEmission,
                (Mathf.Sin(Time.time * glowSpeed) + 1f) / 2f);

            guideMaterial.SetColor("_EmissionColor",
                emissionColor * emission);
        }

        // Pulse Effect
        float scale = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        transform.localScale = originalScale * scale;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Skin_Incision_Trigger") ||
            other.CompareTag("Muscle_Incision_Trigger"))
        {
            gameObject.SetActive(false);
        }
    }
}