using System.Collections.Generic;
using Core.Updater;
using Game.Global;
using Game.Global.Clan;
using Game.Global.RealmInfo;
using Game.Locations;

namespace Game.Battle.Environment
{
	public class ClanBorderInfoUpdater : IUpdater
	{
		private readonly List<ClanBorderInfoView> _clanBorderInfo;

		private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions;

		private readonly RealmBattleStateModel _realmBattleStateModel;

		private readonly RealmInfoModel _realmInfoModel;

		private bool _isInitialized;

		public ClanBorderInfoUpdater(List<ClanBorderInfoView> clanBorderInfo, GlobalModel globalModel, ClanEmblemViewDescriptions clanEmblemViewDescriptions)
		{
		}

		public void Update()
		{
		}

		private void UpdateClanBordersInfo(ClanConquestSectorModel conquestSectorModel)
		{
		}
	}
}
