using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandLine : HistoryCommand
	{
		public Vector2 lineStart;

		public Vector2 lineEnd;

		public float strokeWidth;

		public Color strokeColor;

		public int strokeStyle;

		public float dashLen;

		public float gapLen;

		public int lineCap;

		[SerializeField]
		private SelectionSnapshot selectionBeforeSnapshot;

		public CommandLine()
		{
		}

		public CommandLine(int layerid, string channel, Vector2 lineStart, Vector2 lineEnd, float strokeWidth, Color strokeColor, int strokeStyle, float dashLen, float gapLen, int lineCap, SelectionSnapshot selectionBefore = null)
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
