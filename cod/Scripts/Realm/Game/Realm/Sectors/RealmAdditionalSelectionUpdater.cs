using Core.Updater;
using Game.Global;
using Game.Global.Settings;
using Game.Global.StreamerMode;
using Game.Realm.Map.Selection;

namespace Game.Realm.Sectors
{
	public class RealmAdditionalSelectionUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly RealmAdditionalSelection _view;

		private readonly RealmGridView _gridView;

		private readonly TierViewDescriptions _tierViewDescriptions;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		private bool? _isSelected;

		private bool? _isHovered;

		private float _normalizedDistance;

		public RealmAdditionalSelectionUpdater(GlobalModel globalModel, RealmModel realmModel, RealmAdditionalSelection view, RealmGridView gridView, TierViewDescriptions tierViewDescriptions)
		{
		}

		public void Update()
		{
		}

		private bool IsSelectionSelected(RealmSelection selection)
		{
			return false;
		}
	}
}
