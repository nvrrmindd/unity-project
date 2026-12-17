using UnityEngine;

namespace Echoes
{
    public enum CursorStyle
    {
        Default,
        Inspect,
    }

    /// <summary>Свой курсор: стрелка по умолчанию и «глаз» над тем, что можно осмотреть.</summary>
    public static class GameCursor
    {
        private static readonly Vector2 DefaultHotspot = new Vector2(3, 2);
        private static readonly Vector2 InspectHotspot = new Vector2(16, 16);

        private static Texture2D defaultTexture;
        private static Texture2D inspectTexture;
        private static CursorStyle? current;

        public static void Set(CursorStyle style)
        {
            if (current == style) return;
            current = style;

            if (style == CursorStyle.Inspect)
            {
                if (inspectTexture == null) inspectTexture = Resources.Load<Texture2D>("Cursors/cursor_inspect");
                Cursor.SetCursor(inspectTexture, InspectHotspot, CursorMode.Auto);
            }
            else
            {
                if (defaultTexture == null) defaultTexture = Resources.Load<Texture2D>("Cursors/cursor_default");
                Cursor.SetCursor(defaultTexture, DefaultHotspot, CursorMode.Auto);
            }
        }
    }
}
