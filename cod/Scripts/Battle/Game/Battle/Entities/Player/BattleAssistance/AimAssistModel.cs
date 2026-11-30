using UnityEngine;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	public class AimAssistModel
	{
		public bool IsActive { get; set; }

		public bool HasOppositeInput { get; set; }

		public bool HasTarget { get; private set; }

		public BattleAssistanceTargetModel Target { get; private set; }

		public BattleAssistanceTargetPointModel TargetPoint { get; private set; }

		public Vector2 AimCorrection { get; private set; }

		public float StickinessTimer { get; set; }

		public float BlockTimer { get; set; }

		public void SetTarget(BattleAssistanceTargetModel target, BattleAssistanceTargetPointModel targetPoint, Vector2 aimCorrection)
		{
		}

		public void ClearTarget()
		{
		}
	}
}
