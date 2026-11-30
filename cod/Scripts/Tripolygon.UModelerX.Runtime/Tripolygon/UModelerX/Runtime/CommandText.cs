using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandText : HistoryCommand
	{
		public string text;

		public Vector4 boxRect;

		public string fontName;

		public int fontSize;

		public int fontStyle;

		public int alignment;

		public Color textColor;

		private static Material _fontRenderMaterial;

		public CommandText()
		{
		}

		public CommandText(int layerid, string channel, string text, Vector4 boxRect, string fontName, int fontSize, int fontStyle, int alignment, Color textColor)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}

		public override void ExecuteForPreview(TexturePaintData data, RenderTexture target)
		{
		}

		private static TextGenerationSettings BuildTextGenerationSettings(Font font, int fontSize, FontStyle fontStyle, TextAnchor alignment, float boxW, float boxH)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(TextGenerationSettings);
		}

		public static TextGenerator CreateTextLayout(Font font, string text, int fontSize, FontStyle fontStyle, TextAnchor alignment, float boxW, float boxH)
		{
			return null;
		}

		public static void RenderTextToRT(RenderTexture target, string text, Vector4 boxRect, Font font, int fontSize, FontStyle fontStyle, TextAnchor alignment, Color textColor)
		{
		}

		private static Material GetFontRenderMaterial()
		{
			return null;
		}

		private Font LoadFont()
		{
			return null;
		}
	}
}
