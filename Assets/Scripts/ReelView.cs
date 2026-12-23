using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Jackpot
{
    // Five reusable cells form a continuous strip, clipped to the cabinet window.
    public sealed class ReelView : MonoBehaviour
    {
        private const float Pitch = 104f;
        private readonly RawImage[] cells = new RawImage[5];
        private Texture2D[] art;
        private Symbol current;
        private int phase;
        private Symbol[] resting = new Symbol[5];

        public void Initialize(Texture2D[] symbols, Symbol initial)
        {
            art = symbols;
            current = initial;
            for (int i = 0; i < cells.Length; i++)
            {
                var cell = new GameObject("Symbol " + i, typeof(RectTransform), typeof(RawImage));
                cell.transform.SetParent(transform, false);
                var rt = (RectTransform)cell.transform;
                rt.anchorMin = rt.anchorMax = new Vector2(.5f, .5f);
                rt.sizeDelta = new Vector2(96, 96);
                cells[i] = cell.GetComponent<RawImage>();
                cells[i].raycastTarget = false;
            }
            for (int i = 0; i < resting.Length; i++) resting[i] = (Symbol)(((int)initial + i + 2) % art.Length);
            resting[2] = initial;
            Render(0f, resting, 2);
        }

        public IEnumerator SpinTo(Symbol target, int steps, float duration)
        {
            // Decorative symbols use a deterministic strip, not the outcome RNG.
            var strip = new Symbol[steps + 5];
            for (int i = 0; i < strip.Length; i++) strip[i] = (Symbol)((phase + i) % art.Length);
            for (int i = 0; i < resting.Length; i++) strip[i] = resting[i];
            strip[2] = current;
            strip[steps + 2] = target;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                // Smoothstep ramps speed up and down and stops at an exact symbol center.
                float distance = steps * t * t * (3f - 2f * t);
                int whole = Mathf.Min(steps, Mathf.FloorToInt(distance));
                Render(distance - whole, strip, whole + 2);
                yield return null;
            }
            Render(0f, strip, steps + 2);
            for (int i = 0; i < resting.Length; i++) resting[i] = strip[steps + i];
            current = target;
            phase = (phase + steps) % art.Length;
        }

        private void Render(float fraction, Symbol[] strip, int center)
        {
            for (int i = 0; i < cells.Length; i++)
            {
                int offset = i - 2;
                cells[i].texture = art[(int)strip[center + offset]];
                cells[i].rectTransform.anchoredPosition = new Vector2(0, (offset - fraction) * Pitch);
            }
        }
    }
}
