using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public static class TexturePaintParametricLayerUtility
	{
		public static bool IsRenderableOnChannel(TexturePaintLayer layer, string channel)
		{
			return false;
		}

		public static void RenderParametricContent(TexturePaintLayer layer, RenderTexture target)
		{
		}

		public static Matrix4x4 GetContentToWorld(TexturePaintLayer layer)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Matrix4x4);
		}

		public static Vector2[] GetTransformedQuad(TexturePaintLayer layer)
		{
			return null;
		}

		public static void ApplyMove(TexturePaintLayer layer, Vector2 deltaTextureSpace, int textureWidth, int textureHeight)
		{
		}

		public static void ResetTransform(TexturePaintLayer layer)
		{
		}

		public static Vector2[] GetBaseQuad(TexturePaintLayer layer)
		{
			return null;
		}

		private static Vector2 MultiplyPoint(Matrix4x4 matrix, Vector2 point)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}
	}
}
