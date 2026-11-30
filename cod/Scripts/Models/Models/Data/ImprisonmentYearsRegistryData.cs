using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.PrimitiveSerializer;
using Models.References;

namespace Models.Data
{
	public class ImprisonmentYearsRegistryData : DictionaryData<RegionClusterDescription, RegionImprisonmentYearsData>
	{
		public ImprisonmentYearsRegistryData()
			: base(0, (IPrimitiveSerializer<RegionClusterDescription>)null, (Func<RegionClusterDescription, RegionImprisonmentYearsData>)null)
		{
		}
	}
}
