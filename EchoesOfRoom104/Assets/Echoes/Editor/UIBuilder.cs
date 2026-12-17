using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Echoes.EditorTools
{
    /// <summary>
    /// Editor-скрипт: собирает интерфейс (префаб GameUI и главное меню) в едином стиле.
    /// Кнопки подключаются через persistent listeners — их видно в поле OnClick в Inspector.
    /// </summary>
    public static class UIBuilder
    {
        public const string GameUIPrefabPath = "Assets/Echoes/Prefabs/GameUI.prefab";

        private static readonly Color Gold = new Color(0.78f, 0.61f, 0.24f);
        private static readonly Color Paper = new Color(0.95f, 0.9f, 0.81f);
        private static readonly Color PanelColor = new Color(0.06f, 0.05f, 0.04f, 0.92f);
        private static readonly Color ButtonColor = new Color(0.16f, 0.12f, 0.1f, 0.95f);

        private static Font Font => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // ---------- Префаб GameUI (есть в каждой игровой сцене) ----------

        public static GameObject BuildGameUIPrefab()
        {
            var root = new GameObject("GameUI");
            var gameUI = root.AddComponent<GameUI>();
            root.AddComponent<PlayerInput>();
            Transform canvas = CreateCanvas(root.transform).transform;

            DialogueBox dialogue = BuildDialogue(canvas);
            InventoryBar inventory = BuildInventory(canvas);
            PauseMenu pause = BuildPause(canvas, out SettingsMenu _);
            Keypad keypad = BuildKeypad(canvas);
            ScreenFader fader = BuildFader(canvas);

            gameUI.With("dialogue", dialogue).With("inventory", inventory).With("keypad", keypad)
                  .With("fader", fader).With("pauseMenu", pause);

            EditorTools.EnsureFolder("Assets/Echoes/Prefabs");
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, GameUIPrefabPath);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static DialogueBox BuildDialogue(Transform canvas)
        {
            RectTransform root = Rect("Dialogue", canvas);
            Stretch(root, Vector2.zero, Vector2.one);
            var box = root.gameObject.AddComponent<DialogueBox>();

            Image panel = Img("Panel", root, PanelColor);
            Stretch(panel.rectTransform, new Vector2(0.1f, 0.03f), new Vector2(0.9f, 0.25f));
            Text title = Txt("Title", panel.transform, "", 34, Gold, TextAnchor.UpperLeft, FontStyle.Bold);
            Stretch(title.rectTransform, new Vector2(0, 0.7f), Vector2.one, new Vector2(32, 0), new Vector2(-32, -12));
            Text body = Txt("Body", panel.transform, "", 30, Paper, TextAnchor.UpperLeft);
            Stretch(body.rectTransform, Vector2.zero, new Vector2(1, 0.72f), new Vector2(32, 14), new Vector2(-32, 0));
            panel.gameObject.SetActive(false);

            Text hint = Txt("Hint", root, "", 28, Color.white, TextAnchor.LowerLeft, FontStyle.Italic);
            hint.horizontalOverflow = HorizontalWrapMode.Overflow;
            hint.rectTransform.anchorMin = hint.rectTransform.anchorMax = Vector2.zero;
            hint.rectTransform.pivot = Vector2.zero;
            hint.rectTransform.sizeDelta = new Vector2(500, 40);
            var shadow = hint.gameObject.AddComponent<Shadow>();
            shadow.effectColor = Color.black;
            shadow.effectDistance = new Vector2(2, -2);
            hint.gameObject.SetActive(false);

            return box.With("panel", panel.gameObject).With("titleText", title).With("bodyText", body).With("hintText", hint);
        }

        private static InventoryBar BuildInventory(Transform canvas)
        {
            const int slotCount = 6;
            const float size = 110f;

            RectTransform bar = Rect("Inventory", canvas);
            bar.anchorMin = bar.anchorMax = new Vector2(0.5f, 1f);
            bar.pivot = new Vector2(0.5f, 1f);
            bar.anchoredPosition = new Vector2(0, -18);
            bar.sizeDelta = new Vector2(slotCount * (size + 12) + 24, size + 24);
            bar.gameObject.AddComponent<Image>().color = new Color(0.05f, 0.04f, 0.03f, 0.75f);
            bar.GetComponent<Image>().raycastTarget = false;

            var layout = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(12, 12, 12, 12);
            layout.spacing = 12f;
            layout.childControlWidth = layout.childControlHeight = false;
            layout.childAlignment = TextAnchor.MiddleCenter;

            var slots = new Image[slotCount];
            var icons = new Image[slotCount];
            for (int i = 0; i < slotCount; i++)
            {
                slots[i] = Img($"Slot {i + 1}", bar, new Color(0.2f, 0.16f, 0.13f, 0.95f));
                slots[i].rectTransform.sizeDelta = new Vector2(size, size);
                icons[i] = Img("Icon", slots[i].transform, Color.white);
                Stretch(icons[i].rectTransform, Vector2.zero, Vector2.one, new Vector2(10, 10), new Vector2(-10, -10));
                icons[i].preserveAspect = true;
                icons[i].enabled = false;
            }

            Image drag = Img("Drag Icon", bar, Color.white);
            drag.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            drag.rectTransform.sizeDelta = new Vector2(size, size);
            drag.preserveAspect = true;
            drag.gameObject.SetActive(false);

            return bar.gameObject.AddComponent<InventoryBar>().With("slots", slots).With("icons", icons).With("dragIcon", drag);
        }

        private static PauseMenu BuildPause(Transform canvas, out SettingsMenu settings)
        {
            RectTransform root = Rect("Pause", canvas);
            Stretch(root, Vector2.zero, Vector2.one);
            var pause = root.gameObject.AddComponent<PauseMenu>();

            Button menuButton = Btn("MENU", root, 28);
            var rect = (RectTransform)menuButton.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one;
            rect.sizeDelta = new Vector2(160, 64);
            rect.anchoredPosition = new Vector2(-24, -24);
            UnityEventTools.AddPersistentListener(menuButton.onClick, pause.Open);

            GameObject window = Modal("Window", root, new Vector2(560, 470), out Transform content);
            Title("Paused", content);
            UnityEventTools.AddPersistentListener(Btn("Resume", content).onClick, pause.Resume);
            UnityEventTools.AddPersistentListener(Btn("Settings", content).onClick, pause.OpenSettings);
            UnityEventTools.AddPersistentListener(Btn("Main Menu", content).onClick, pause.QuitToMainMenu);
            window.SetActive(false);

            settings = BuildSettings(canvas, window);
            return pause.With("window", window).With("settings", settings);
        }

        public static SettingsMenu BuildSettings(Transform canvas, GameObject returnTo)
        {
            RectTransform root = Rect("Settings", canvas);
            Stretch(root, Vector2.zero, Vector2.one);
            var settings = root.gameObject.AddComponent<SettingsMenu>();

            GameObject window = Modal("Window", root, new Vector2(720, 600), out Transform content);
            Title("Settings", content);
            Slider music = SliderRow("Music", content);
            UnityEventTools.AddPersistentListener(music.onValueChanged, settings.SetMusic);
            Slider sfx = SliderRow("Sound effects", content);
            UnityEventTools.AddPersistentListener(sfx.onValueChanged, settings.SetSfx);
            Toggle fullscreen = ToggleRow("Fullscreen", content);
            UnityEventTools.AddPersistentListener(fullscreen.onValueChanged, settings.SetFullscreen);
            UnityEventTools.AddPersistentListener(Btn("Back", content).onClick, settings.Back);
            window.SetActive(false);

            return settings.With("window", window).With("musicSlider", music).With("sfxSlider", sfx)
                           .With("fullscreenToggle", fullscreen).With("returnTo", returnTo);
        }

        private static Keypad BuildKeypad(Transform canvas)
        {
            RectTransform root = Rect("Keypad", canvas);
            Stretch(root, Vector2.zero, Vector2.one);
            var keypad = root.gameObject.AddComponent<Keypad>();

            GameObject window = Modal("Window", root, new Vector2(560, 880), out Transform content);
            Text title = Title("", content);
            Text display = Txt("Display", content, "_ _ _ _", 64, Paper, TextAnchor.MiddleCenter, FontStyle.Bold);
            Height(display.gameObject, 90);
            Text feedback = Txt("Feedback", content, "", 26, new Color(0.85f, 0.3f, 0.3f), TextAnchor.MiddleCenter, FontStyle.Italic);
            Height(feedback.gameObject, 36);

            RectTransform grid = Rect("Keys", content);
            Height(grid.gameObject, 4 * 100 + 3 * 14);
            var gridLayout = grid.gameObject.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(140, 100);
            gridLayout.spacing = new Vector2(14, 14);
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 3;
            gridLayout.childAlignment = TextAnchor.MiddleCenter;

            foreach (string key in new[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "C", "0", "OK" })
            {
                UnityEventTools.AddStringPersistentListener(Btn(key, grid, 44).onClick, keypad.Press, key);
            }
            UnityEventTools.AddPersistentListener(Btn("Close", content, 32, 70).onClick, keypad.Close);
            window.SetActive(false);

            return keypad.With("window", window).With("titleText", title).With("display", display).With("feedback", feedback);
        }

        private static ScreenFader BuildFader(Transform canvas)
        {
            RectTransform root = Rect("Fader", canvas);
            Stretch(root, Vector2.zero, Vector2.one);
            var fader = root.gameObject.AddComponent<ScreenFader>();

            Image overlay = Img("Overlay", root, Color.black, true);
            Stretch(overlay.rectTransform, Vector2.zero, Vector2.one);
            Text title = Txt("Title", root, "", 72, new Color(Paper.r, Paper.g, Paper.b, 0f), TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch(title.rectTransform, Vector2.zero, Vector2.one);

            return fader.With("overlay", overlay).With("title", title);
        }

        // ---------- Главное меню ----------

        public static void BuildMainMenu()
        {
            var menuObject = new GameObject("Main Menu");
            var menu = menuObject.AddComponent<MainMenu>();
            Transform canvas = CreateCanvas(menuObject.transform).transform;

            RectTransform column = Rect("Menu Column", canvas);
            Stretch(column, new Vector2(0.06f, 0.1f), new Vector2(0.4f, 0.92f));
            var layout = column.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 18f;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            Height(Txt("Title Top", column, "Echoes of", 84, Paper, TextAnchor.LowerLeft, FontStyle.Bold).gameObject, 100);
            Height(Txt("Title Bottom", column, "Room 104", 96, Gold, TextAnchor.UpperLeft, FontStyle.Bold).gameObject, 130);

            Button continueButton = Btn("Continue", column, 34, 84);
            UnityEventTools.AddPersistentListener(continueButton.onClick, menu.Continue);
            UnityEventTools.AddPersistentListener(Btn("New Game", column, 34, 84).onClick, menu.NewGame);
            UnityEventTools.AddPersistentListener(Btn("Settings", column, 34, 84).onClick, menu.OpenSettings);
            UnityEventTools.AddPersistentListener(Btn("Quit", column, 34, 84).onClick, menu.Quit);

            SettingsMenu settings = BuildSettings(canvas, null);
            menu.With("continueButton", continueButton)
                .With("continueLabel", continueButton.GetComponentInChildren<Text>())
                .With("settings", settings);
        }

        // ---------- Базовые элементы ----------

        private static Canvas CreateCanvas(Transform parent)
        {
            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(parent, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; // адаптивный UI
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        private static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static void Stretch(RectTransform rect, Vector2 min, Vector2 max, Vector2 offsetMin = default, Vector2 offsetMax = default)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }

        private static Image Img(string name, Transform parent, Color color, bool blocksClicks = false)
        {
            var image = Rect(name, parent).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = blocksClicks;
            return image;
        }

        private static Text Txt(string name, Transform parent, string content, int size, Color color,
            TextAnchor alignment = TextAnchor.UpperLeft, FontStyle style = FontStyle.Normal)
        {
            var text = Rect(name, parent).gameObject.AddComponent<Text>();
            text.font = Font;
            text.text = content;
            text.fontSize = size;
            text.color = color;
            text.alignment = alignment;
            text.fontStyle = style;
            text.raycastTarget = false;
            return text;
        }

        private static void Height(GameObject go, float height)
        {
            var element = go.AddComponent<LayoutElement>();
            element.preferredHeight = element.minHeight = height;
        }

        private static Button Btn(string label, Transform parent, int fontSize = 34, float height = 80)
        {
            Image background = Img(label + " Button", parent, ButtonColor, true);
            var button = background.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(1.6f, 1.35f, 0.9f);
            colors.pressedColor = new Color(0.7f, 0.6f, 0.5f);
            button.colors = colors;

            Text text = Txt("Label", background.transform, label, fontSize, Paper, TextAnchor.MiddleCenter);
            Stretch(text.rectTransform, Vector2.zero, Vector2.one);
            Height(background.gameObject, height);
            return button;
        }

        private static Text Title(string content, Transform parent)
        {
            Text title = Txt("Title", parent, content, 46, Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            Height(title.gameObject, 66);
            return title;
        }

        /// <summary>Модальное окно: затемнение на весь экран + панель по центру с вертикальной раскладкой.</summary>
        private static GameObject Modal(string name, Transform parent, Vector2 size, out Transform content)
        {
            RectTransform root = Rect(name, parent);
            Stretch(root, Vector2.zero, Vector2.one);
            Image dim = Img("Dim", root, new Color(0, 0, 0, 0.65f), true);
            Stretch(dim.rectTransform, Vector2.zero, Vector2.one);

            Image panel = Img("Panel", root, PanelColor, true);
            panel.rectTransform.anchorMin = panel.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            panel.rectTransform.sizeDelta = size;
            var layout = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(48, 48, 36, 36);
            layout.spacing = 16f;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            content = panel.transform;
            return root.gameObject;
        }

        private static Slider SliderRow(string label, Transform parent)
        {
            RectTransform row = Rect(label, parent);
            Height(row.gameObject, 90);
            Text title = Txt("Label", row, label, 30, Paper);
            Stretch(title.rectTransform, new Vector2(0, 0.55f), Vector2.one);

            RectTransform sliderRect = Rect("Slider", row);
            Stretch(sliderRect, new Vector2(0, 0.1f), new Vector2(1, 0.45f));
            var slider = sliderRect.gameObject.AddComponent<Slider>();
            Image track = Img("Track", sliderRect, new Color(0.25f, 0.22f, 0.2f), true);
            Stretch(track.rectTransform, Vector2.zero, Vector2.one);
            RectTransform fillArea = Rect("Fill Area", sliderRect);
            Stretch(fillArea, Vector2.zero, Vector2.one);
            Image fill = Img("Fill", fillArea, Gold);
            Stretch(fill.rectTransform, Vector2.zero, Vector2.one);
            RectTransform handleArea = Rect("Handle Area", sliderRect);
            Stretch(handleArea, Vector2.zero, Vector2.one, new Vector2(15, 0), new Vector2(-15, 0));
            Image handle = Img("Handle", handleArea, Paper, true);
            handle.rectTransform.sizeDelta = new Vector2(30, 0);

            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.value = 0.7f;
            return slider;
        }

        private static Toggle ToggleRow(string label, Transform parent)
        {
            RectTransform row = Rect(label, parent);
            Height(row.gameObject, 60);
            var toggle = row.gameObject.AddComponent<Toggle>();

            Image box = Img("Box", row, new Color(0.25f, 0.22f, 0.2f), true);
            box.rectTransform.anchorMin = box.rectTransform.anchorMax = box.rectTransform.pivot = new Vector2(0, 0.5f);
            box.rectTransform.sizeDelta = new Vector2(44, 44);
            Image check = Img("Checkmark", box.transform, Gold);
            Stretch(check.rectTransform, Vector2.zero, Vector2.one, new Vector2(8, 8), new Vector2(-8, -8));
            Text text = Txt("Label", row, label, 30, Paper, TextAnchor.MiddleLeft);
            Stretch(text.rectTransform, Vector2.zero, Vector2.one, new Vector2(64, 0), Vector2.zero);

            toggle.targetGraphic = box;
            toggle.graphic = check;
            toggle.isOn = true;
            return toggle;
        }
    }
}
