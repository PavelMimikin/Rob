using Models.Physics.PhysicsBodies;
using UnityEngine;

namespace Game.Battle.Target
{
	public struct InteractAreaHitResult
	{
		private enum ResultType
		{
			Valid = 0,
			InvalidByProvider = 1,
			InvalidByCondition = 2,
			InvalidByAngle = 3,
			InvalidByPriority = 4,
			InvalidByInteractArea = 5,
			InvalidByServerRaycast = 6,
			NotFoundByEntityId = 7,
			OutsideArea = 8
		}

		public struct InvalidByConditionResult
		{
			public InteractAreasConditionType Condition;
		}

		public struct InvalidByAngleResult
		{
			public float Dot;

			public float RequiredDot;
		}

		public struct InvalidByPriorityResult
		{
			public float Dot;

			public float HighestDot;
		}

		private ResultType _result;

		private InvalidByConditionResult _invalidByCondition;

		private InvalidByAngleResult _invalidByAngle;

		private InvalidByPriorityResult _invalidByPriority;

		private TargetCheckerHitResult.InvalidByServerRaycastResult _invalidByServerRaycast;

		public new string ToString()
		{
			return null;
		}

		public void SetValid()
		{
		}

		public void SetInvalidByProvider()
		{
		}

		public void SetInvalidByCondition(InteractAreasConditionType condition)
		{
		}

		public void SetInvalidByAngle(float dot, float requiredDot)
		{
		}

		public void SetInvalidByPriority(float dot, float highestDot)
		{
		}

		public void SetInvalidByInteractArea()
		{
		}

		public void SetNotFoundByEntityId()
		{
		}

		public void SetInvalidByServerRaycast(Vector3 interactPosition, PhysicsBodyId physicsBodyId, Vector3 contactPosition, int entityId)
		{
		}

		public void SetOutsideArea()
		{
		}

		public bool IsValid()
		{
			return false;
		}

		public bool IsOutsideArea()
		{
			return false;
		}

		public bool IsInvalidByCondition()
		{
			return false;
		}

		public bool TryGetInvalidByCondition(out InvalidByConditionResult result)
		{
			result = default(InvalidByConditionResult);
			return false;
		}

		public bool TryGetInvalidByAngle(out InvalidByAngleResult result)
		{
			result = default(InvalidByAngleResult);
			return false;
		}

		public bool TryGetInvalidByPriority(out InvalidByPriorityResult result)
		{
			result = default(InvalidByPriorityResult);
			return false;
		}

		public bool TryGetInvalidByServerRaycast(out TargetCheckerHitResult.InvalidByServerRaycastResult result)
		{
			result = default(TargetCheckerHitResult.InvalidByServerRaycastResult);
			return false;
		}

		public Color GetColor()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color);
		}
	}
}
