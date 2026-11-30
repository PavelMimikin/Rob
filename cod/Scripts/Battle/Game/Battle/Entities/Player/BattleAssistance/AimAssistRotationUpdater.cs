using Core.Updater;
using Game.Battle.EntityModel.Player;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	public class AimAssistRotationUpdater : IUpdater
	{
		private readonly BattleAssistanceModel _battleAssistanceModel;

		private readonly AimAssistModel _aimAssistModel;

		private readonly PlayerRotationInputModel _rotationInputModel;

		public AimAssistRotationUpdater(BattleModel battleModel, PlayerEntityModel playerModel)
		{
		}

		public void Update()
		{
		}
	}
}
