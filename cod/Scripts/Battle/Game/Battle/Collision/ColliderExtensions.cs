using UnityEngine;

namespace Game.Battle.Collision
{
	public static class ColliderExtensions
	{
		private const float _eps = 0.001f;

		public static bool IsInsideCollider(this Collider collider, Vector3 point)
		{
			return false;
		}

		public static bool IsPlayerInsideVisionObstacle(this Collider collider, Vector3 playerPosition)
		{
			return false;
		}
	}
}
