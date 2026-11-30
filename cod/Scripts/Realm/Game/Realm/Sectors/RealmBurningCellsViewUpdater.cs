using Core.Updater;

namespace Game.Realm.Sectors
{
	public class RealmBurningCellsViewUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly RealmBurnCellsView _view;

		private readonly TierViewDescriptions _tierViewDescriptions;

		private bool _isUpdated;

		private float _normalizedDistance;

		public RealmBurningCellsViewUpdater(RealmModel realmModel, RealmBurnCellsView view, TierViewDescriptions tierViewDescriptions)
		{
		}

		public void Update()
		{
		}
	}
}
