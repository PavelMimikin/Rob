using Core.Updater;
using Game.Global;
using Game.Global.Models;
using Game.Global.Settings;
using Game.Global.StreamerMode;
using Game.Shared.Models;
using Models.References.Realm;
using UnityEngine;

namespace Game.Realm.Sectors
{
	public class RealmSectorCenterUpdater : IUpdater
	{
		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly RealmModel _realmModel;

		private readonly SectorDescription _sectorDescription;

		private readonly RealmSectorCenterView _cellsView;

		private readonly TierViewDescriptions _tierViewDescriptions;

		private readonly RegionUserModel _regionUserModel;

		private readonly bool _hasUnlockAnimation;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		private bool _isUpdated;

		private bool _isConquestSector;

		private bool _isHovered;

		private Color _cellsColor;

		private readonly bool _isBurned;

		private bool _hasAnyOwners;

		public RealmSectorCenterUpdater(GlobalModel globalModel, RealmModel realmModel, RealmSectorCenterView cellsView, SectorDescription description, bool isBurned, TierViewDescriptions tierViewDescriptions)
		{
		}

		public void Update()
		{
		}

		private void GetOutlineParams(out float outlineWidth, out Color outlineColor, out Color cellsColor, out bool isHovered, out bool isSelected)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			outlineWidth = default(float);
			outlineColor = default(Color);
			cellsColor = default(Color);
			isHovered = default(bool);
			isSelected = default(bool);
		}

		private void UpdateScrollSound(bool isHovered)
		{
		}
	}
}
