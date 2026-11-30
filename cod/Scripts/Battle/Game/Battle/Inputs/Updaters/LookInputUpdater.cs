using System.Numerics;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Models.Prediction.BattleInput;

namespace Game.Battle.Inputs.Updaters
{
	public class LookInputUpdater : IUpdater
	{
		private const float _lookDirectionEpsSqr = 1E-05f;

		private const float _shootingLookDirectionEpsSqr = 9.999999E-09f;

		private readonly PlayerRotationInputModel _playerRotationInput;

		private readonly BattleInputModel _battleInputModel;

		private readonly ShotIntentionModel _shotIntentionModel;

		private Vector2 _lookDirection;

		public LookInputUpdater(PlayerRotationInputModel playerRotationInput, BattleInputModel battleInputModel, ShotIntentionModel shotIntentionModel)
		{
		}

		public void Update()
		{
		}
	}
}
