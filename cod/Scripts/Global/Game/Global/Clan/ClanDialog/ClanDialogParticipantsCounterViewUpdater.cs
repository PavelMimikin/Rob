using Core.Updater;
using Game.Global.Clan.Model;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanDialogParticipantsCounterViewUpdater : IUpdater
	{
		private readonly ClanDialogView _view;

		private readonly ClanModel _clanModel;

		private int _wasCount;

		public ClanDialogParticipantsCounterViewUpdater(ClanDialogView view, ClanModel clanModel)
		{
		}

		public void Update()
		{
		}
	}
}
