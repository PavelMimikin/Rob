using Core;
using Core.Updater;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanClearModelOnTabChangeUpdater : IUpdater
	{
		private readonly ClanDialogModel _dialogModel;

		private ClanTabs? _tab;

		public ClanClearModelOnTabChangeUpdater(ClanDialogModel dialogModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
