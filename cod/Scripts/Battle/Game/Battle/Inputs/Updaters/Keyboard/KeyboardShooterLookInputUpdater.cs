using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Shared.Models;

namespace Game.Battle.Inputs.Updaters.Keyboard
{
	public class KeyboardShooterLookInputUpdater : IUpdater
	{
		private const float _rollChangeSpeed = 3f;

		private readonly float _pitchThreshold;

		private readonly PlayerRotationInputModel _playerRotationInput;

		private readonly SensitivityModel _sensitivityModel;

		private readonly InputActions.BattleActions _actions;

		public KeyboardShooterLookInputUpdater(PlayerRotationInputModel playerRotationInput, SensitivityModel sensitivityModel, InputActions.BattleActions actions)
		{
		}

		public void Update()
		{
		}
	}
}
