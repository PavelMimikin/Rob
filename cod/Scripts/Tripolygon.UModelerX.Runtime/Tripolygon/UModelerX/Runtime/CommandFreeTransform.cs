using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandFreeTransform : SelectionHistoryCommand
	{
		public Vector2 scale;

		public float rotation;

		public Vector2 anchorUV;

		public Vector2 centerUV;

		public Vector2 shear;

		public Vector2[] cornerOffsetsUV;

		public Rect obbBoundsForDistort;

		public Vector2[] srcQuadCornersUV;

		public Vector2[] newQuadCorners;

		public CommandFreeTransform()
		{
		}

		public CommandFreeTransform(int layerid, string channel, Vector2 scale, float rotation, Vector2 anchorUV, Vector2 centerUV, SelectionSnapshot beforeState)
		{
		}

		public CommandFreeTransform(int layerid, string channel, Vector2 scale, float rotation, Vector2 anchorUV, Vector2 centerUV, Vector2 shear, Vector2[] cornerOffsetsUV, Rect obbBoundsForDistort, SelectionSnapshot beforeState)
		{
		}

		public CommandFreeTransform(int layerid, string channel, Vector2 scale, float rotation, Vector2 anchorUV, Vector2 centerUV, Vector2 shear, Vector2[] cornerOffsetsUV, Rect obbBoundsForDistort, Vector2[] srcQuadCornersUV, Vector2[] newQuadCorners, SelectionSnapshot beforeState)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}

		public override void ExecuteForPreview(TexturePaintData texturePaintData, RenderTexture target)
		{
		}

		private void RefreshLayerAfterExecute(TexturePaintData texturePaintData)
		{
		}
	}
}
