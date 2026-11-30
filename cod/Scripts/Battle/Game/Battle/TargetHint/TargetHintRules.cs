using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.TargetHint
{
	public static class TargetHintRules
	{
		public static bool IsBlockedBySolidObject(int raycastNum, RaycastHit[] raycastHits, float distanceToHint, HashSet<Collider> ignoreColliders, HashSet<Collider> targetHintBlockingGlasses)
		{
			return false;
		}

		private static float GetNearestIgnoreDistance(int raycastNum, RaycastHit[] raycastHits, HashSet<Collider> ignoreColliders)
		{
			return 0f;
		}

		private static float GetSolidObjectDistance(HashSet<Collider> ignoreColliders, HashSet<Collider> targetHintBlockingGlasses, RaycastHit raycastHit, float solidObjectDistance, float nearestIgnoreDistance)
		{
			return 0f;
		}
	}
}
