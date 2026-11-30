using Models.Physics.PhysicsBodies;
using UnityEngine;

namespace Game.Battle.Target
{
	public struct TargetCheckerHitResult
	{
		public struct NotFoundByEntityIdResult
		{
			public int EntityId;
		}

		public struct InvalidByDistanceResult
		{
			public Vector3 FromPosition;

			public Vector3 ToPosition;

			public float MaxDistance;
		}

		public struct InvalidByServerRaycastResult
		{
			public Vector3 InteractPosition;

			public PhysicsBodyId PhysicsBodyId;

			public Vector3 ContactPosition;

			public int EntityId;
		}

		private enum ResultType
		{
			Valid = 0,
			NotFoundByEntityId = 1,
			InvalidByDistance = 2,
			InvalidByServerRaycast = 3
		}

		private ResultType _result;

		private NotFoundByEntityIdResult _notFoundByEntityId;

		private InvalidByDistanceResult _invalidByDistance;

		private InvalidByServerRaycastResult _invalidByServerRaycast;

		public new string ToString()
		{
			return null;
		}

		public void SetValid()
		{
		}

		public void SetNotFoundByEntityId(int entityId)
		{
		}

		public void SetInvalidByDistance(Vector3 fromPosition, Vector3 toPosition, float maxDistance)
		{
		}

		public void SetInvalidByServerRaycast(Vector3 interactPosition, PhysicsBodyId physicsBodyId, Vector3 contactPosition, int entityId)
		{
		}

		public bool TryGetNotFoundByEntityId(out NotFoundByEntityIdResult result)
		{
			result = default(NotFoundByEntityIdResult);
			return false;
		}

		public bool TryGetInvalidByDistance(out InvalidByDistanceResult result)
		{
			result = default(InvalidByDistanceResult);
			return false;
		}

		public bool TryGetInvalidByServerRaycast(out InvalidByServerRaycastResult result)
		{
			result = default(InvalidByServerRaycastResult);
			return false;
		}
	}
}
