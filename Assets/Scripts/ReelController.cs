using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ReelController : MonoBehaviour
{
    [SerializeField] private Image centerSymbol;
    [SerializeField] private float symbolSpacing = 125f;

    private Image[] visibleSymbols;
[SerializeField] private AudioManager audioManager;
    public bool IsSpinning { get; private set; }

    private void Awake()
    {
        // Find the actual Symbol child, not the reel itself.
        Transform symbolChild = transform.Find("Symbol");

        if (symbolChild != null)
            centerSymbol = symbolChild.GetComponent<Image>();

        if (centerSymbol == null ||
            centerSymbol.transform.parent != transform)
        {
            Debug.LogError(name + ": Invalid Center Symbol.");
            return;
        }

        visibleSymbols = new Image[5];

        for (int i = 0; i < visibleSymbols.Length; i++)
        {
            if (i == 2)
            {
                visibleSymbols[i] = centerSymbol;
            }
            else
            {
                // Create only an Image, never clone a ReelController.
                GameObject obj = new GameObject(
                    "ExtraSymbol_" + i,
                    typeof(RectTransform),
                    typeof(CanvasRenderer),
                    typeof(Image));

                obj.transform.SetParent(transform, false);

                Image image = obj.GetComponent<Image>();

                image.sprite = centerSymbol.sprite;
                image.preserveAspect = true;

                RectTransform rect = image.rectTransform;

                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);

                rect.sizeDelta =
                    centerSymbol.rectTransform.sizeDelta;

                visibleSymbols[i] = image;
            }

            // Ensure consistent symbol proportions across all reels.
visibleSymbols[i].raycastTarget = false;
visibleSymbols[i].type = Image.Type.Simple;
visibleSymbols[i].preserveAspect = true;
visibleSymbols[i].useSpriteMesh = false;

visibleSymbols[i].rectTransform.sizeDelta =
    new Vector2(110f, 110f);

visibleSymbols[i].rectTransform.localScale =
    Vector3.one;

            visibleSymbols[i].rectTransform.anchoredPosition =
                new Vector2(0, (i - 2) * symbolSpacing);

            visibleSymbols[i].enabled = i == 2;
        }
    }

    public IEnumerator Spin(
        Sprite[] symbols, int targetIndex, float duration)
    {
        if (IsSpinning || visibleSymbols == null)
            yield break;

        if (symbols == null || symbols.Length == 0 ||
            targetIndex < 0 || targetIndex >= symbols.Length)
            yield break;

        IsSpinning = true;

        duration = Mathf.Max(duration, 0.1f);

        int steps = Mathf.Max(
            8, Mathf.RoundToInt(duration * 12f));

        Sprite[] sequence = new Sprite[steps + 5];

        for (int i = 0; i < sequence.Length; i++)
        {
            sequence[i] =
                symbols[Random.Range(0, symbols.Length)];
        }

        sequence[2] = centerSymbol.sprite;
        sequence[steps + 2] = symbols[targetIndex];

        foreach (Image symbol in visibleSymbols)
            symbol.enabled = true;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress =
                Mathf.Clamp01(elapsed / duration);

            float eased =
                Mathf.SmoothStep(0f, 1f, progress);

            UpdateReel(sequence, eased * steps);

            yield return null;
        }

       UpdateReel(sequence, steps);

// Show only the center symbol when the reel stops.
for (int i = 0; i < visibleSymbols.Length; i++)
{
    visibleSymbols[i].enabled = (i == 2);
}

IsSpinning = false;;
// Play a sound when this reel stops.
if (audioManager != null)
    audioManager.PlayReelStop();
    }

    private void UpdateReel(Sprite[] sequence, float position)
    {
        int step = Mathf.FloorToInt(position);

        float offset =
            (position - step) * symbolSpacing;

        for (int i = 0; i < visibleSymbols.Length; i++)
        {
            visibleSymbols[i].sprite = sequence[step + i];

            visibleSymbols[i].rectTransform.anchoredPosition =
                new Vector2(
                    0, (i - 2) * symbolSpacing - offset);
        }
    }
}
