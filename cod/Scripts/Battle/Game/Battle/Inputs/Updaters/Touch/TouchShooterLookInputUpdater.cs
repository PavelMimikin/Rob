using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Ui;
using Game.Battle.Ui.Look;
using Game.Shared.Models;
using UI;

namespace Game.Battle.Inputs.Updaters.Touch
{
	public class TouchShooterLookInputUpdater : IUpdater
	{
		private const float _rollChangeSpeed = 3f;

		private readonly float _pitchThreshold;

		private readonly PlayerRotationInputModel _playerRotationInput;

		private readonly SensitivityModel _sensitivityModel;

		private readonly LookView _lookView;

		private readonly PointerButtonView _shotRight;

		private readonly LookView _shotRightLookView;

		public TouchShooterLookInputUpdater(PlayerRotationInputModel playerRotationInput, SensitivityModel sensitivityModel, TouchUiView touchUiView)
		{
		}

		public void Update()
		{
		}
	}
}
