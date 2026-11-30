namespace Game.Battle.Entities.Player.BattleAssistance
{
	public class AutoFireModel
	{
		public bool IsActive { get; set; }

		public bool IsFiring { get; set; }

		public bool HasTarget { get; private set; }

		public BattleAssistanceTargetModel Target { get; private set; }

		public void SetTarget(BattleAssistanceTargetModel target)
		{
		}

		public void ClearTarget()
		{
		}
	}
}
