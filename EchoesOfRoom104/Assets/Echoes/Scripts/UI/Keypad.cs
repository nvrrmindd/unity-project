using System;
using UnityEngine;
using UnityEngine.UI;

namespace Echoes
{
    /// <summary>Кодовый замок. Кнопки цифр вызывают Press("1"), Press("2")... (настроено в OnClick кнопок).</summary>
    public class Keypad : MonoBehaviour
    {
        private const int CodeLength = 4;

        [SerializeField] private GameObject window;
        [SerializeField] private Text titleText;
        [SerializeField] private Text display;
        [SerializeField] private Text feedback;

        private string input = "";
        private Func<string, bool> onSubmit; // проверка кода; true = код верный

        public bool IsOpen => window.activeSelf;

        public void Open(string title, Func<string, bool> submitCallback)
        {
            onSubmit = submitCallback;
            titleText.text = title;
            input = "";
            feedback.text = "";
            UpdateDisplay();
            window.SetActive(true);
        }

        public void Close()
        {
            window.SetActive(false);
        }

        public void Press(string key)
        {
            AudioManager.Instance.PlaySfx(Sounds.Click);
            feedback.text = "";

            if (key == "C") input = "";
            else if (key == "OK") Submit();
            else if (input.Length < CodeLength) input += key;

            UpdateDisplay();
        }

        private void Submit()
        {
            if (input.Length < CodeLength)
            {
                feedback.text = "Enter 4 digits.";
                return;
            }

            if (!onSubmit(input))
            {
                AudioManager.Instance.PlaySfx(Sounds.Error);
                feedback.text = "Nothing happens.";
                input = "";
            }
        }

        private void UpdateDisplay()
        {
            string shown = "";
            for (int i = 0; i < CodeLength; i++) shown += (i < input.Length ? input[i].ToString() : "_") + " ";
            display.text = shown.Trim();
        }
    }
}
