using UnityEngine;

namespace Game.Battle.Entities.Grenade.Models
{
	public class GrenadePathModel
	{
		public Vector3[] SourcePoints;

		public Vector3? CollisionPoint;

		public int SourceCount;

		public bool IsActive;

		public int MaxIterations;

		public static void UpdateTrailPoints(Vector3[] sourcePoints, int sourceCount, Vector3[] pathPoints, float intensityStep, float rangeStep, float easingWidth, int iterations)
		{
		}

		private static Vector3 OrthogonalProjection(Vector3 line, Vector3 point)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		private static float ProcessIntencityStep(float step)
		{
			return 0f;
		}
	}
}
