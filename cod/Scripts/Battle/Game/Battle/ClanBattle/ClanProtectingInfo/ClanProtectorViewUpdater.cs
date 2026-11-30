using Core.Updater;
using Game.Global;
using Game.Global.Clan;
using Game.Global.UI;
using Models.References.ClanBattle;

namespace Game.Battle.ClanBattle.ClanProtectingInfo
{
	public class ClanProtectorViewUpdater : IUpdater
	{
		private readonly ClanConquestObjectTypeDescription _objectType;

		private readonly ClanInfoProtectorView _protectorView;

		private readonly IRealmInfoSourceModel _realmInfoSourceModel;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions;

		private bool _isInitialized;

		public ClanProtectorViewUpdater(GlobalModel globalModel, ClanConquestObjectTypeDescription objectType, ClanInfoProtectorView protectorView, ClanEmblemViewDescriptions clanEmblemViewDescriptions)
		{
		}

		public void Update()
		{
		}

		private void UpdateProtectorView()
		{
		}
	}
}
