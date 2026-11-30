using Core.Updater;
using Game.Global;
using Game.Global.Models;
using Game.Global.PlayerPrefsFile;
using Models.Models.Realm;
using Models.References;
using Models.References.Realm;

namespace Game.Realm.Map.Ownership
{
	public class RealmMapOwnershipModelUpdater : IUpdater
	{
		private readonly PlayerPrefsModel _playerPrefsModel;

		private readonly RealmMapOwnershipChangesModel _realmMapOwnershipChangesModel;

		private readonly RegionUserModel _regionUserModel;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly IRealmInfoSourceModel _realmInfoSourceModel;

		private bool _initialCheckIsDone;

		private readonly RealmVersion _realmVersion;

		public RealmMapOwnershipModelUpdater(GlobalModel globalModel, RealmModel realmModel)
		{
		}

		public void Update()
		{
		}

		private void ClearModel()
		{
		}

		private void UpdateModel()
		{
		}

		private void UpdateOwnership()
		{
		}

		private void UpdateSettlementOwnership(SectorDescription sectorDescription)
		{
		}

		private void UpdateSectorOwnership(SectorDescription sectorDescription)
		{
		}

		private bool HasSeenSector(SectorDescription sectorDescription)
		{
			return false;
		}

		private bool HasSeenSectorClan(SectorDescription sectorDescription, string clanId)
		{
			return false;
		}

		private void AddSector(SectorDescription sectorDescription, string clanId)
		{
		}

		private void RemoveSector(SectorDescription sectorDescription)
		{
		}

		private bool HasSeenSettlement(SectorDescription sectorDescription, SettlementDescription settlementDescription)
		{
			return false;
		}

		private void AddSettlement(SectorDescription sectorDescription, SettlementDescription settlementDescription)
		{
		}

		private void RemoveSettlement(SectorDescription sectorDescription, SettlementDescription settlementDescription)
		{
		}
	}
}
