using UnityEngine;

namespace Game.Battle
{
	public class PlayerHitClusterModel
	{
		private readonly float _clusterDistanceSqr;

		private readonly float _clusterDuration;

		private Vector3 _lastHitPosition;

		private float _lastHitTime;

		private bool _simplifyHitVfx;

		public PlayerHitClusterModel(float clusterDistance, float clusterDuration)
		{
		}

		public bool ShouldSimplifyHitVfx(Vector3 position, float time)
		{
			return false;
		}
	}
}
