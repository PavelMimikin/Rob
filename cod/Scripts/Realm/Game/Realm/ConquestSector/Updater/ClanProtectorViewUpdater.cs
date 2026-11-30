using Core.Updater;
using Game.Global;
using Game.Global.Clan;
using Game.Global.UI;
using Models.References.Realm;

namespace Game.Realm.ConquestSector.Updater
{
	public class ClanProtectorViewUpdater : IUpdater
	{
		private readonly SectorDescription _objectType;

		private readonly ClanInfoProtectorView _protectorView;

		private readonly IRealmInfoSourceModel _realmInfoSourceModel;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions;

		private bool _isInitialized;

		public ClanProtectorViewUpdater(SectorDescription objectType, ClanInfoProtectorView protectorView, IRealmInfoSourceModel realmInfoSourceModel, RealmInfoModel realmInfoModel, ClanEmblemViewDescriptions clanEmblemViewDescriptions)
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
