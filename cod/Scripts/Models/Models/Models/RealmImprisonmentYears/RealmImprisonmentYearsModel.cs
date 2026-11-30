using System.Collections.Generic;
using Models.Data;
using Models.Models.Realm;
using Models.References;

namespace Models.Models.RealmImprisonmentYears
{
	public class RealmImprisonmentYearsModel
	{
		private readonly ImprisonmentYearsRegistryData _data;

		private readonly List<int> _expiredRealmIds;

		private readonly List<RegionClusterDescription> _emptyRegions;

		public RealmImprisonmentYearsModel(ImprisonmentYearsRegistryData data)
		{
		}

		public int GetYears(RegionClusterDescription region, int realmId)
		{
			return 0;
		}

		public void Set(RegionClusterDescription region, int realmId, long realmStartTs, RealmVersion realmVersion, int years, long now)
		{
		}

		public bool TrySetYears(RegionClusterDescription region, int realmId, int years)
		{
			return false;
		}

		public void Clear()
		{
		}

		private bool TryGetRealm(RegionClusterDescription region, int realmId, out RealmImprisonmentYearsData realmImprisonmentYears)
		{
			realmImprisonmentYears = null;
			return false;
		}

		private void RemoveExpired(long now)
		{
		}

		private void RemoveExpired(RegionImprisonmentYearsData regionImprisonmentYears, long now)
		{
		}
	}
}
