using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandEraseBrush2D : CommandDrawBrush2D
	{
		public CommandEraseBrush2D()
		{
		}

		public CommandEraseBrush2D(int layerid, string channel, Vector3[] brushpositions, float brushsize, BrushShape brushshape, float hardness, Color color, SelectionSnapshot selectionBefore = null)
		{
		}

		public CommandEraseBrush2D(int layerid, string channel, Vector3[] brushpositions, float[] brushsizes, Color[] colors, BrushShape brushshape, float hardness, SelectionSnapshot selectionBefore = null)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}

		public override void ExecuteForPreview(TexturePaintData texturePaintData, RenderTexture target)
		{
		}

		private void ApplyEraseSelectionMask(RenderTexture eraseResult, RenderTexture original, RenderTexture mask)
		{
		}

		private void EraseBrush2D(TexturePaintData texturePaintData, RenderTexture maintex, RenderTexture source)
		{
		}
	}
}
