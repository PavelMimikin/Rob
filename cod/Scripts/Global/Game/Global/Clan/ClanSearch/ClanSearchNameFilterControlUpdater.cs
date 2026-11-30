using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global.ModalDialog;
using UI;

namespace Game.Global.Clan.ClanSearch
{
	public class ClanSearchNameFilterControlUpdater : IUpdater
	{
		private readonly ClanSearchDialogModel _dialogModel;

		private readonly ClanSearchDialogView _dialogView;

		private readonly ModalInputFieldModel _inputFieldModel;

		private readonly InputFieldView _inputFieldView;

		private ClanSearchFilter _wasFilter;

		private readonly ModalInputFieldUpdater _inputFieldUpdater;

		public ClanSearchNameFilterControlUpdater(ClanSearchDialogModel dialogModel, ClanSearchDialogView dialogView, GlobalScreenContent globalScreenContent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable, ModalInputFieldModel inputFieldModel)
		{
		}

		public void Update()
		{
		}
	}
}
