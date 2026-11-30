using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandEraseBrush : CommandBrush
	{
		public bool oldBrush;

		public CommandEraseBrush()
		{
		}

		public CommandEraseBrush(string channel, int layerid, Vector3 cameraposition, Vector3 cameradirection, Vector3[] position, Vector3 cameraup, float[] brushsize, BrushShape brushshape, float hardness, Color[] colors, bool frontonly, bool iso, bool lineMode, SelectionSnapshot selectionBefore = null)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}

		public override void ExecuteForPreview(TexturePaintData texturePaintData, RenderTexture target)
		{
		}

		private void EraseBrush(TexturePaintData texturePaintData, RenderTexture maintex)
		{
		}
	}
}
