using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class GLUtility
	{
		private static Material previewMaterial;

		private static Material material;

		public static Material PreviewMaterial
		{
			get
			{
				return null;
			}
		}

		public static Material Material
		{
			get
			{
				return null;
			}
		}

		public static void Begin(int mode, bool zTest = true)
		{
		}

		public static void Clear(bool clearDepth, bool clearColor, Color backgroundColor, float depth = 1f)
		{
		}

		public static void SetColor(Color color)
		{
		}

		public static void End()
		{
		}

		public static void DrawLine(Vector3 v0, Vector3 v1)
		{
		}

		public static void DrawTriangle(Vector3 v0, Vector3 v1, Vector3 v2)
		{
		}

		public static void DrawCircle(Vector3 p, float r, int segment = 20)
		{
		}

		public static void DrawCircle(Vector3 p, Vector3 right, Vector3 up, int segment = 20)
		{
		}

		public static void DrawQuadLine(Vector3 v0, Vector3 v1)
		{
		}

		public static void DrawQuad(Vector3 v0, Vector3 v1, Vector3 v2, Vector3 v3)
		{
		}

		public static void PushMatrix()
		{
		}

		public static void PopMatrix()
		{
		}

		public static void Viewport(Rect pixelRect)
		{
		}

		public static void LoadIdentity()
		{
		}

		public static void LoadProjectionMatrix(Matrix4x4 proj)
		{
		}
	}
}
