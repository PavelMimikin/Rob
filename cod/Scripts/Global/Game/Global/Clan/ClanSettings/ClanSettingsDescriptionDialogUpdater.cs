using Core.Updater;

namespace Game.Global.Clan.ClanSettings
{
	public class ClanSettingsDescriptionDialogUpdater : IUpdater
	{
		private readonly ClanSettingsDialogModel _dialogModel;

		private readonly InputFieldWithErrorView _inputFieldWithErrorView;

		public ClanSettingsDescriptionDialogUpdater(ClanSettingsDialogModel dialogModel, InputFieldWithErrorView inputFieldWithErrorView, InputFieldWithLimitCounterView inputFieldWithLimitCounterView)
		{
		}

		public void Update()
		{
		}
	}
}
