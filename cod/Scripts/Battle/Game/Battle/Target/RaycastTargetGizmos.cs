using UnityEngine;

namespace Game.Battle.Target
{
	public static class RaycastTargetGizmos
	{
		public static void OnDrawGizmos(Transform transform, Vector3 center, RaycastTargetOptions options, float coneLength = 1.5f, int segments = 12)
		{
		}

		public static void OnDrawGizmos(Transform transform, Vector3 center, Vector3 faceDirection, float coneAngle, float coneLength = 1.5f, int segments = 12)
		{
		}

		private static void DrawArc(Vector3 start, float angle, Vector3 axis, int segments)
		{
		}
	}
}
