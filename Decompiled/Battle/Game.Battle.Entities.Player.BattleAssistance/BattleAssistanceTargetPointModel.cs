using UnityEngine;

namespace Game.Battle.Entities.Player.BattleAssistance;

public class BattleAssistanceTargetPointModel
{
	private readonly Transform _transform;

	public float DistanceFromScreenCenter { get; set; }

	public bool IsInRange { get; set; }

	public bool IsInScreenCircle { get; set; }

	public bool IsReachableByRaycast { get; set; }

	public TargetPointRange? RangeType { get; }

	public Vector3 WorldPosition
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public BattleAssistanceTargetPointModel(Transform transform, TargetPointRange? range = null)
	{
	}

	public void Reset()
	{
	}
}
