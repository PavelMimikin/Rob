using Core.Updater;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.EntityModel.Player;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	public class AimAssistTargetUpdater : IUpdater
	{
		private readonly BattleCameraModel _battleCameraModel;

		private readonly PlayerRotationInputModel _rotationInputModel;

		private readonly BattleAssistanceModel _battleAssistanceModel;

		private readonly AimAssistModel _aimAssistModel;

		public AimAssistTargetUpdater(BattleModel battleModel, PlayerEntityModel playerModel)
		{
		}

		public void Update()
		{
		}

		private void SetTarget(BattleAssistanceTargetModel battleAssistanceTarget, BattleAssistanceTargetPointModel battleAssistanceTargetPoint)
		{
		}
	}
}
