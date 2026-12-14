using System.Collections;
using UnityEngine;

public class WinCelebration : MonoBehaviour
{
    [SerializeField] private float duration = 0.8f;
    [SerializeField] private float pulseScale = 1.25f;

    private Vector3 originalScale;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    public IEnumerator Celebrate()
    {
        float elapsed = 0f;
        float safeDuration = Mathf.Max(duration, 0.01f);

        // Pulse the winning message twice.
        while (elapsed < safeDuration)
        {
            elapsed += Time.deltaTime;

            float progress =
                Mathf.Clamp01(elapsed / safeDuration);

            float pulse = Mathf.Abs(
                Mathf.Sin(progress * Mathf.PI * 2f));

            float scale = Mathf.Lerp(
                1f, pulseScale, pulse);

            transform.localScale = originalScale * scale;

            yield return null;
        }

        // Restore the original text size.
        transform.localScale = originalScale;
    }
}
