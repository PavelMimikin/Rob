using UnityEngine;

namespace Game.Battle.Target
{
	public struct TargetHitResult
	{
		public struct InvalidByRaycastTargetOptionsResult
		{
			public RaycastTargetOptions RaycastTargetOptions;
		}

		public struct InvalidByPriorityResult
		{
			public int WasTargetPriority;

			public int FoundTargetPriority;
		}

		private enum ResultType
		{
			Valid = 0,
			IsObstacle = 1,
			InvalidByObstacle = 2,
			InvalidByRaycastTargetOptions = 3,
			InvalidByPriority = 4,
			InvalidByChecker = 5
		}

		private ResultType _result;

		private TargetCheckerHitResult _targetCheckerHitResult;

		private InvalidByRaycastTargetOptionsResult _invalidByRaycastTargetOptions;

		private InvalidByPriorityResult _invalidByPriority;

		public new string ToString()
		{
			return null;
		}

		public void SetValid()
		{
		}

		public void SetIsObstacle()
		{
		}

		public void SetInvalidByObstacle()
		{
		}

		public void SetInvalidByRaycastTargetOptions(RaycastTargetOptions raycastTargetOptions)
		{
		}

		public void SetInvalidByPriority(int wasTargetPriority, int foundTargetPriority)
		{
		}

		public void SetInvalidByChecker(TargetCheckerHitResult targetCheckerHitResult)
		{
		}

		public bool IsValid()
		{
			return false;
		}

		public bool IsObstacle()
		{
			return false;
		}

		public bool TryGetInvalidByRaycastTargetOptions(out InvalidByRaycastTargetOptionsResult result)
		{
			result = default(InvalidByRaycastTargetOptionsResult);
			return false;
		}

		public bool TryGetInvalidByPriority(out InvalidByPriorityResult result)
		{
			result = default(InvalidByPriorityResult);
			return false;
		}

		public bool TryGetInvalidByChecker(out TargetCheckerHitResult result)
		{
			result = default(TargetCheckerHitResult);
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
