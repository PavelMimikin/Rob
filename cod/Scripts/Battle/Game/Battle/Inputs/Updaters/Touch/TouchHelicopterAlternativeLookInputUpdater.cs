using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Ui.Look;
using Game.Global.Settings;
using Game.Shared.Models;

namespace Game.Battle.Inputs.Updaters.Touch
{
	public class TouchHelicopterAlternativeLookInputUpdater : IUpdater
	{
		private readonly PlayerRotationInputModel _playerRotationInput;

		private readonly float _topThreshold;

		private readonly float _bottomThreshold;

		private readonly SensitivityModel _sensitivityModel;

		private readonly LookView _lookView;

		private readonly IChangeBufferValue<HelicopterInputSetting> _helicopterInput;

		public TouchHelicopterAlternativeLookInputUpdater(PlayerRotationInputModel playerRotationInput, SensitivityModel sensitivityModel, LookView lookView, float upLookPitchThreshold, float downLookPitchThreshold, IChangeBufferValue<HelicopterInputSetting> helicopterInput)
		{
		}

		public void Update()
		{
		}
	}
}
