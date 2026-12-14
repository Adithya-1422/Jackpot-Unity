using System.Collections;
using UnityEngine;

public class LeverController : MonoBehaviour
{
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private float pullScale = 0.35f;

    private RectTransform leverRect;
    private Vector3 originalScale;
    private Vector2 originalPosition;
    private bool isAnimating;

    private void Awake()
    {
        leverRect = GetComponent<RectTransform>();
        originalScale = leverRect.localScale;
        originalPosition = leverRect.anchoredPosition;
    }

    public void PullLever()
    {
        if (!isAnimating)
            StartCoroutine(AnimateLever());
    }

    private IEnumerator AnimateLever()
    {
        isAnimating = true;
        float elapsed = 0f;

        float animationDuration = Mathf.Max(duration, 0.01f);

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;

            float progress =
                Mathf.Clamp01(elapsed / animationDuration);

            // Smooth pulling and returning motion.
            float pull = Mathf.Sin(progress * Mathf.PI);
            pull *= pull;

            float scaleY = Mathf.Lerp(1f, pullScale, pull);

            leverRect.localScale = new Vector3(
                originalScale.x,
                originalScale.y * scaleY,
                originalScale.z
            );

            // Keep the bottom of the lever near its socket.
            float offset = leverRect.rect.height
                * leverRect.pivot.y
                * originalScale.y
                * (1f - scaleY);

            leverRect.anchoredPosition =
                originalPosition - new Vector2(0, offset);

            yield return null;
        }

        // Restore the original position and scale.
        leverRect.localScale = originalScale;
        leverRect.anchoredPosition = originalPosition;

        isAnimating = false;
    }
}
