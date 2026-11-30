using Core;
using Core.Updater;
using Game.Global;
using Game.Global.Models;
using Game.Global.Settings;
using Game.Global.StreamerMode;
using Game.Shared.Models;
using Models.References;
using Models.References.Realm;
using UnityEngine;

namespace Game.Realm.Sectors
{
	public class RealmSectorUpdater : IUpdater
	{
		private readonly SettlementOwnersModel _settlementOwnersModel;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly RegionUserModel _regionUserModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly RealmModel _realmModel;

		private readonly SectorDescription _sectorDescription;

		private readonly RealmCellsView _cellsView;

		private readonly TierViewDescriptions _tierViewDescriptions;

		private readonly RealmCellViewModel[] _cachedColors;

		private readonly IRealmInfoSourceModel _realmInfoSourceModel;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		private int _playerOwnedSettlementsAmount;

		private readonly bool _canBuySettlement;

		private bool _isUpdated;

		private bool _isStreamerMode;

		private bool _isHovered;

		private float _normalizedDistance;

		public RealmSectorUpdater(GlobalModel globalModel, RealmModel realmModel, SectorDescription sectorDescription, RealmCellsView cellsView, TierViewDescriptions tierViewDescriptions, IRegisterDisposable registerDisposable)
		{
		}

		private void OnChanged()
		{
		}

		public void Update()
		{
		}

		private RealmCellViewModel[] GetSettlementColors()
		{
			return null;
		}

		private Color GetSettlementColor(SettlementDescription settlement)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color);
		}

		private Color GetSettlementColorNoAlpha(SettlementDescription settlement)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color);
		}

		private void GetOutlineParams(out float outlineWidth, out Color outlineColor, out bool isHovered, out bool isSelected, out bool isSelectedByCamera)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			outlineWidth = default(float);
			outlineColor = default(Color);
			isHovered = default(bool);
			isSelected = default(bool);
			isSelectedByCamera = default(bool);
		}

		private void GetCellParams(out float edgeWidth, out Color edgeColor)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			edgeWidth = default(float);
			edgeColor = default(Color);
		}

		private void UpdateScrollSound(bool isHovered)
		{
		}
	}
}
