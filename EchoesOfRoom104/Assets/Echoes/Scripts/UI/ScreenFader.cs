using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Echoes
{
    /// <summary>Чёрный экран для переходов между сценами и титров.</summary>
    public class ScreenFader : MonoBehaviour
    {
        [SerializeField] private Image overlay;
        [SerializeField] private Text title;

        public bool IsBlocking => overlay.color.a > 0.01f;

        public void SetOpaque() => SetOverlayAlpha(1f);

        public IEnumerator FadeTo(float targetAlpha, float duration)
        {
            float startAlpha = overlay.color.a;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                SetOverlayAlpha(Mathf.Lerp(startAlpha, targetAlpha, t / duration));
                yield return null;
            }
            SetOverlayAlpha(targetAlpha);
        }

        /// <summary>Текст на чёрном экране: появляется, держится, исчезает.</summary>
        public IEnumerator ShowTitle(string text, float holdSeconds)
        {
            title.text = text;
            yield return FadeTitle(0f, 1f, 0.6f);
            yield return new WaitForSeconds(holdSeconds);
            yield return FadeTitle(1f, 0f, 0.6f);
        }

        private IEnumerator FadeTitle(float from, float to, float duration)
        {
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                SetTitleAlpha(Mathf.Lerp(from, to, t / duration));
                yield return null;
            }
            SetTitleAlpha(to);
        }

        private void SetOverlayAlpha(float alpha)
        {
            overlay.color = new Color(0f, 0f, 0f, alpha);
            overlay.raycastTarget = alpha > 0.01f;
        }

        private void SetTitleAlpha(float alpha)
        {
            Color c = title.color;
            title.color = new Color(c.r, c.g, c.b, alpha);
        }
    }
}
