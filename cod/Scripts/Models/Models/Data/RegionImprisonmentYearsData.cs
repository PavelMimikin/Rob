using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.PrimitiveSerializer;

namespace Models.Data
{
	public class RegionImprisonmentYearsData : DictionaryData<int, RealmImprisonmentYearsData>
	{
		public RegionImprisonmentYearsData()
			: base(0, (IPrimitiveSerializer<int>)null, (Func<int, RealmImprisonmentYearsData>)null)
		{
		}
	}
}
