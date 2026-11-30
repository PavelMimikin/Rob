using Core.Updater;
using Models.References.Realm;

namespace Game.Realm.Sectors
{
	public class RealmDottedLineViewUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly TierViewDescriptions _tierViewDescriptions;

		private readonly RealmDottedLineView _view;

		private readonly SectorDescription _sectorDescription1;

		private readonly SectorDescription _sectorDescription2;

		public RealmDottedLineViewUpdater(RealmModel realmModel, TierViewDescriptions tierViewDescriptions, RealmDottedLineView view)
		{
		}

		public void Update()
		{
		}
	}
}
