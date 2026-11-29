using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.Entities.Player.BattleAssistance;

public class BattleAssistanceTargetModel
{
	private readonly BattleAssistanceTargetView _view;

	public float DistanceToPlayer { get; set; }

	public bool IsInScreenRange { get; set; }

	public bool CheckAdditionalPoints { get; set; }

	public BattleAssistanceTargetPointModel MainTargetPointModel { get; }

	public HashSet<BattleAssistanceTargetPointModel> AdditionalTargetPointModels { get; }

	public Vector3 WorldCenterPoint
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public BattleAssistanceTargetModel(BattleAssistanceTargetView battleAssistanceTargetView)
	{
	}

	public void Reset()
	{
	}
}
