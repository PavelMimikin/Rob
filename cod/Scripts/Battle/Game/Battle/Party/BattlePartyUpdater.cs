using Core;
using Core.Updater;
using Game.Global;
using Game.Global.Localization;
using Game.Global.Party;
using Models.Data.Party;
using Network.Connections;

namespace Game.Battle.Party
{
	public class BattlePartyUpdater : IUpdater
	{
		private readonly PartyModel _partyModel;

		private readonly BattlePartyData _battlePartyData;

		private readonly IUpdater _updater;

		public BattlePartyUpdater(GlobalModel globalModel, BattleModel battleModel, PlayerPartyData playerPartyData, IRoomConnections roomConnections, PartyLocalization partyLocalization, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
