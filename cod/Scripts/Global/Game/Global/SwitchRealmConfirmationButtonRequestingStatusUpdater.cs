using Core.Updater;
using Utils.UiState;

namespace Game.Global
{
	public class SwitchRealmConfirmationButtonRequestingStatusUpdater : IUpdater
	{
		private readonly StateElementBase _state;

		private readonly SwitchRealmDialogModel _dialog;

		private const int _loading = 0;

		private const int _icon = 1;

		public SwitchRealmConfirmationButtonRequestingStatusUpdater(StateElementBase state, SwitchRealmDialogModel dialog)
		{
		}

		public void Update()
		{
		}
	}
}
