using UnityEngine;

namespace Game.Battle.Target;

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
		Valid,
		IsObstacle,
		InvalidByObstacle,
		InvalidByRaycastTargetOptions,
		InvalidByPriority,
		InvalidByChecker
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
		result = default;
		return false;
	}

	public bool TryGetInvalidByPriority(out InvalidByPriorityResult result)
	{
		result = default;
		return false;
	}

	public bool TryGetInvalidByChecker(out TargetCheckerHitResult result)
	{
		result = default;
		return false;
	}

	public Color GetColor()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}
}
