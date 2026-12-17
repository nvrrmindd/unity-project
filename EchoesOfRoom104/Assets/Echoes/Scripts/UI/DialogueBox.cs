using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Echoes
{
    /// <summary>Панель с текстом внизу экрана (буквы печатаются по одной) и подсказка у курсора.</summary>
    public class DialogueBox : MonoBehaviour
    {
        private const float CharactersPerSecond = 50f;

        [SerializeField] private GameObject panel;
        [SerializeField] private Text titleText;
        [SerializeField] private Text bodyText;
        [SerializeField] private Text hintText;

        private Coroutine typingRoutine;
        private string fullText;

        public bool IsTyping { get; private set; }

        public void Show(string title, string text)
        {
            panel.SetActive(true);
            titleText.text = title;
            fullText = text;

            if (typingRoutine != null) StopCoroutine(typingRoutine);
            typingRoutine = StartCoroutine(TypeText(text));
        }

        public void Hide()
        {
            if (typingRoutine != null) StopCoroutine(typingRoutine);
            IsTyping = false;
            panel.SetActive(false);
        }

        public void CompleteTyping()
        {
            if (typingRoutine != null) StopCoroutine(typingRoutine);
            bodyText.text = fullText;
            IsTyping = false;
        }

        /// <summary>Подсказка рядом с курсором (null — спрятать).</summary>
        public void ShowHint(string hint, Vector2 screenPosition)
        {
            bool visible = !string.IsNullOrEmpty(hint);
            hintText.gameObject.SetActive(visible);
            if (!visible) return;

            hintText.text = hint;
            hintText.rectTransform.position = screenPosition + new Vector2(28f, 28f);
        }

        private IEnumerator TypeText(string text)
        {
            IsTyping = true;
            bodyText.text = "";

            var delay = new WaitForSeconds(1f / CharactersPerSecond);
            foreach (char c in text)
            {
                bodyText.text += c;
                yield return delay;
            }

            IsTyping = false;
        }
    }
}
