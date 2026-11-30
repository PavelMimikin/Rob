using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class FFDImpl
	{
		private static Vector3 QuadraticBezier(Vector3 P0, Vector3 P1, Vector3 P2, float t)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		private static Vector3 CubeBezier(Vector3 P0, Vector3 P1, Vector3 P2, Vector3 P3, float t)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static void FFDTransform(EdMesh outEdMesh, Vector3[] points, int segment, Vector3 boundMin, Vector3 boundMax)
		{
		}

		public static EdMesh ExecuteFFD(EdMesh inEdMesh, EdMesh outMesh, int segment, FFDModifier.Properties properties)
		{
			return null;
		}
	}
}
