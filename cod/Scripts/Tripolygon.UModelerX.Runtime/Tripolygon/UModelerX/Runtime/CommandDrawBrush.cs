using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandDrawBrush : CommandBrush
	{
		public bool lineMode;

		public bool oldBrush;

		public CommandDrawBrush()
		{
		}

		public CommandDrawBrush(string channel, int layerid, Vector3 cameraposition, Vector3 cameradirection, Vector3[] position, Vector3 cameraup, float[] brushsize, BrushShape brushshape, float hardness, Color[] colors, bool frontonly, bool iso, bool lineMode, SelectionSnapshot selectionBefore = null)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}

		public override void ExecuteForPreview(TexturePaintData texturePaintData, RenderTexture target)
		{
		}

		private void DrawBrush(TexturePaintData texturePaintData, RenderTexture maintex, RenderTexture sourceTex)
		{
		}
	}
}
