using UnityEngine;

public class EnergyOrb : MonoBehaviour
{
    [Header("Visual Settings")]
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float pulseAmount = 0.2f;

    private Vector3 originalScale;
    private float pulseTimer = 0f;

    private void Start()
    {
        originalScale = transform.localScale;
        
        // Random initial pulse offset for variety
        pulseTimer = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Update()
    {
        // Rotate the orb
        transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);

        // Pulse effect
        pulseTimer += Time.deltaTime * pulseSpeed;
        float scaleFactor = 1f + Mathf.Sin(pulseTimer) * pulseAmount;
        transform.localScale = originalScale * scaleFactor;
    }
}

