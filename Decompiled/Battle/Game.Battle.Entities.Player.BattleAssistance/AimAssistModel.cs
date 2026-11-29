using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Entities.Player.BattleAssistance;

public class AimAssistModel
{
	public bool IsActive { get; set; }

	public bool HasOppositeInput { get; set; }

	public bool HasTarget { get; private set; }

	public BattleAssistanceTargetModel Target { get; private set; }

	public BattleAssistanceTargetPointModel TargetPoint { get; private set; }

	public Vector2 AimCorrection
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public float StickinessTimer { get; set; }

	public float BlockTimer { get; set; }

	public void SetTarget(BattleAssistanceTargetModel target, BattleAssistanceTargetPointModel targetPoint, Vector2 aimCorrection)
	{
	}

	public void ClearTarget()
	{
	}
}
