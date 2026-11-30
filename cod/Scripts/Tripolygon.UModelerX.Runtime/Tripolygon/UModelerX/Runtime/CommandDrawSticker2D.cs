using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandDrawSticker2D : HistoryCommand
	{
		public List<Vector2> positions;

		public List<float> rotations;

		public List<float> decalsizes;

		public List<Color> colors;

		public Texture texture;

		[SerializeField]
		private SelectionSnapshot selectionBeforeSnapshot;

		public CommandDrawSticker2D()
		{
		}

		public CommandDrawSticker2D(int layerid, string channel, Vector3 brushposition, float rotation, float size, Texture texture, Color color, SelectionSnapshot selectionBefore = null)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}

		public override void ExecuteForPreview(TexturePaintData texturePaintData, RenderTexture target)
		{
		}

		public bool Combine(Vector3 brushPosition, float rotation, float size, Texture texture, Color color)
		{
			return false;
		}

		private void DrawSticker2D(TexturePaintData texturePaintData, RenderTexture target)
		{
		}
	}
}
