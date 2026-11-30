using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	internal sealed class TexturePaintShapeParametricLayerStrategy : ITexturePaintParametricLayerStrategy
	{
		private static Vector2 SnapShapePointToPixelGrid(Vector2 textureSpacePoint)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public void RenderContent(TexturePaintLayer layer, RenderTexture target)
		{
		}

		public Vector2[] GetBaseQuad(TexturePaintLayer layer)
		{
			return null;
		}

		private static void GetDashGapLength(int strokeStyle, float strokeWidth, out float dashLength, out float gapLength)
		{
			dashLength = default(float);
			gapLength = default(float);
		}
	}
}
