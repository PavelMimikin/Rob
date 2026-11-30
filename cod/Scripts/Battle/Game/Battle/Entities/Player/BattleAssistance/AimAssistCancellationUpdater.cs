using Core.Updater;
using Game.Battle.Entities.Player.Recoil;
using Game.Battle.EntityModel.Player;
using UnityEngine;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	public class AimAssistCancellationUpdater : IUpdater
	{
		private readonly AimAssistModel _aimAssistModel;

		private readonly RecoilModel _recoilModel;

		private readonly PlayerRotationInputModel _rotationInputModel;

		private readonly AimAssistViewDescription _aimAssistViewDescription;

		public AimAssistCancellationUpdater(BattleModel battleModel, PlayerEntityModel playerModel, BattleAssistanceViewDescription battleAssistanceViewDescription)
		{
		}

		public void Update()
		{
		}

		private bool HasInputConflictWithCorrection(Vector2 lookInput)
		{
			return false;
		}
	}
}
