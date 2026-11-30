using Core.Updater;
using Game.Global;
using Game.Global.Models;
using Game.Global.Settings;
using Game.Global.StreamerMode;
using Models.Models.Realm;
using Models.Models.RegionUserSettlement;
using Models.References.Realm;
using UnityEngine;

namespace Game.Realm.Sectors
{
	public class RealmSectorSettlementCellsUpdater : IUpdater
	{
		private readonly SectorDescription _sectorDescription;

		private readonly RealmCellsView _sectorView;

		private readonly Material _defaultPopulationMaterial;

		private readonly Material _selfPopulationMaterial;

		private readonly IRealmInfoSourceModel _realmInfoSourceModel;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly RegionUserModel _regionUserModel;

		private readonly RegionUserSettlementModel _settlementModel;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		private bool _isInitialized;

		private bool _isStreamerMode;

		private readonly RealmVersion _realmVersion;

		private readonly int _settlementsCount;

		public RealmSectorSettlementCellsUpdater(GlobalModel globalModel, SectorDescription sectorDescription, RealmCellsView sectorView, Material defaultPopulationMaterial, Material selfPopulationMaterial)
		{
		}

		public void Update()
		{
		}
	}
}
