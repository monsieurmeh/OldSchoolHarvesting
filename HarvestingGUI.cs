using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace OldSchoolHarvesting
{
    internal static class HarvestingGUI
    {
        internal const float BarHeightToScreenRatio = 0.02f;
        internal const float BarWidthToScreenRatio = 0.15f;
        internal const float BarYPositionFromBottom01 = 0.55f;
        internal const float LabelYOffsetPixels = 80f;
        internal const float LabelHeightPixels = 60f;
        internal const int FontSize = 48;

        private readonly static Color FontColor = new Color(0.85f, 0.82f, 0.75f);
        private readonly static Color BackgroundColor = new Color(0f, 0f, 0f, 0.65f);
        private readonly static Color ProgressBarColor = new Color(0.15f, 0.14f, 0.13f, 0.9f);
        private readonly static Color ProgressFillColor = new Color(0.85f, 0.82f, 0.75f, 1f);

        internal static Texture2D? sProgressFillTexture;
        internal static Texture2D? sBackgroundTexture;
        internal static Texture2D? sProgressBarTexture;
        internal static Font? sGameFont;


        internal static void OnGui(bool isHarvesting, bool isQuartering, float progress)
        {
            if (!isHarvesting && !isQuartering)
                return;

            EnsureTextures();

            float sw = Screen.width;
            float sh = Screen.height;

            GUI.DrawTexture(new Rect(0, 0, sw, sh), sBackgroundTexture);

            float barWidth = sw * BarWidthToScreenRatio;
            float barHeight = sh * BarHeightToScreenRatio;
            float barX = (sw - barWidth) / 2f;
            float barY = sh * BarYPositionFromBottom01;

            GUIStyle labelStyle = new(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = FontSize,
                normal = { textColor = FontColor }
            };
            if (sGameFont != null)
                labelStyle.font = sGameFont;

            string label = isQuartering ? "QUARTERING..." : "HARVESTING...";
            GUI.Label(new Rect(0, barY - LabelYOffsetPixels, sw, LabelHeightPixels), label, labelStyle);
            GUI.DrawTexture(new Rect(barX, barY, barWidth, barHeight), sProgressBarTexture);

            float fillWidth = barWidth * Mathf.Clamp01(progress);
            if (fillWidth > 0f)
                GUI.DrawTexture(new Rect(barX, barY, fillWidth, barHeight), sProgressFillTexture);
        }


        internal static void EnsureTextures()
        {
            EnsureBackgroundTexture();
            EnsureProgressBarTexture();
            EnsureProgressFillTexture();
            EnsureGameFont();
        }


        internal static void EnsureBackgroundTexture()
        {
            if (sBackgroundTexture != null) return;

            sBackgroundTexture = new Texture2D(1, 1);
            sBackgroundTexture.SetPixel(0, 0, BackgroundColor);
            sBackgroundTexture.Apply();
        }


        internal static void EnsureProgressBarTexture()
        {
            if (sProgressBarTexture != null) return;

            sProgressBarTexture = new Texture2D(1, 1);
            sProgressBarTexture.SetPixel(0, 0, ProgressBarColor);
            sProgressBarTexture.Apply();
        }


        internal static void EnsureProgressFillTexture()
        {
            if (sProgressFillTexture != null) return;

            sProgressFillTexture = new Texture2D(1, 1);
            sProgressFillTexture.SetPixel(0, 0, ProgressFillColor);
            sProgressFillTexture.Apply();
        }


        internal static void EnsureGameFont()
        {
            if (sGameFont != null) return;

            Font[] fonts = Resources.FindObjectsOfTypeAll<Font>();
            if (TryGetPreferredFont(fonts, out sGameFont)) return;
            if (TryGetFallbackFont(fonts, out sGameFont)) return;
            MelonLogger.Error("Could not get font!");
        }


        internal static bool TryGetPreferredFont(IList<Font> fonts, out Font preferredFont)
        {
            preferredFont = null;
            foreach (Font font in fonts)
            {
                string fname = font.name.ToLowerInvariant();
                if (fname.Contains("freeman") || fname.Contains("calibri") || fname.Contains("tld"))
                {
                    preferredFont = font;
                    break;
                }
            }
            return preferredFont != null;
        }


        internal static bool TryGetFallbackFont(IList<Font> fonts, out Font fallbackFont)
        {
            fallbackFont = null;
            foreach (Font font in fonts)
            {
                string fname = font.name.ToLowerInvariant();
                if (!font.name.Equals("Arial", System.StringComparison.OrdinalIgnoreCase))
                {
                    fallbackFont = font;
                    break;
                }
            }
            return fallbackFont != null;
        }
    }
}
