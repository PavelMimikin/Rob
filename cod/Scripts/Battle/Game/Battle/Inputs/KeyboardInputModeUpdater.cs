using Core.Updater;
using Game.Shared;

namespace Game.Battle.Inputs
{
	public class KeyboardInputModeUpdater : IUpdater
	{
		private readonly KeyboardMouseControlsSettingsModel _controlsSettingsModel;

		private readonly InputModel _crouch;

		private readonly InputModel _aim;

		private readonly InputModel _sprint;

		public KeyboardInputModeUpdater(KeyboardMouseControlsSettingsModel controlsSettingsModel, InputModel crouch, InputModel aim, InputModel sprint)
		{
		}

		public void Update()
		{
		}
	}
}
