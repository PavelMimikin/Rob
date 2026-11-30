using Core.Updater;
using Game.Global;
using Game.Global.Settings;
using Game.Global.StreamerMode;
using Game.Realm.Map.Selection;
using Game.Shared.Models;
using JetBrains.Annotations;
using UnityEngine;

namespace Game.Realm.Sectors
{
	public class RealmSelectionCellUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly RealmGridView _view;

		private readonly TierViewDescriptions _tierViewDescriptions;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		[CanBeNull]
		private RealmSelection _hoverSelection;

		public RealmSelectionCellUpdater(GlobalModel globalModel, RealmModel realmModel, RealmGridView view, TierViewDescriptions tierViewDescriptions)
		{
		}

		public void Update()
		{
		}

		private void UpdateSelection(RealmSelection visibleSelection)
		{
		}

		private void UpdateHover(RealmSelection visibleSelection)
		{
		}

		private bool TryGetSelectionPosition(RealmSelection selection, out Vector3 position)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			position = default(Vector3);
			return false;
		}

		private void UpdateScrollSound([CanBeNull] RealmSelection selection)
		{
		}
	}
}
