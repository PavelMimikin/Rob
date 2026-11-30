using Core.Updater;
using Game.Global.Clan.Model;
using Game.Global.ModalDialog.Button;

namespace Game.Global.Clan.ClanBetDialog
{
	public class ClanBetButtonUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly ButtonModel _buttonModel;

		private readonly ClanModel _clanModel;

		private readonly ClanBattleBetModel _clanBattleBetModel;

		private bool _wasAddingClanBattleBet;

		public ClanBetButtonUpdater(GlobalModel globalModel, ButtonModel buttonModel, ClanBattleBetModel clanBattleBetModel)
		{
		}

		public void Update()
		{
		}
	}
}
