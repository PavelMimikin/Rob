using Core.Updater;
using Game.Realm.Map.Selection;

namespace Game.Realm.Map.InfoPanel
{
	public class RealmInfoPanelIntentionUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private RealmSelection _lastSelection;

		public RealmInfoPanelIntentionUpdater(RealmModel realmModel)
		{
		}

		public void Update()
		{
		}
	}
}
