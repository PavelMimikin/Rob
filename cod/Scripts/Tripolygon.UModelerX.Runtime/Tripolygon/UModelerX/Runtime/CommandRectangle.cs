using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandRectangle : HistoryCommand
	{
		public Vector4 shapeRect;

		public float cornerRadius;

		public float strokeWidth;

		public Color strokeColor;

		public Color fillColor;

		public int strokeStyle;

		public float dashLen;

		public float gapLen;

		[SerializeField]
		private SelectionSnapshot selectionBeforeSnapshot;

		public CommandRectangle()
		{
		}

		public CommandRectangle(int layerid, string channel, Vector4 shapeRect, float cornerRadius, float strokeWidth, Color strokeColor, Color fillColor, int strokeStyle, float dashLen, float gapLen, SelectionSnapshot selectionBefore = null)
		{
		}

		private RenderTexture GetSelectionMask(TexturePaintData data)
		{
			return null;
		}

		private static void ApplySelectionMask(RenderTexture source, RenderTexture target, RenderTexture mask, Vector2 maskOffset)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}

		public override void ExecuteForPreview(TexturePaintData data, RenderTexture target)
		{
		}
	}
}
