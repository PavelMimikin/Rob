using Core.Updater;
using Game.Global.Inputs;

namespace Game.Steam
{
	public class DisableInputsBySteamOverlayUpdater : IUpdater
	{
		private readonly ISteamAdapter _steamAdapter;

		private readonly InputsEnabledModel _inputsEnabledModel;

		private bool _enabled;

		public DisableInputsBySteamOverlayUpdater(ISteamAdapter steamAdapter, InputsEnabledModel inputsEnabledModel)
		{
		}

		public void Update()
		{
		}
	}
}
