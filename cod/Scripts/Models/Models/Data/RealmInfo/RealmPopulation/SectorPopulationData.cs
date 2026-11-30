using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.PrimitiveSerializer;
using Models.References;

namespace Models.Data.RealmInfo.RealmPopulation
{
	public class SectorPopulationData : DictionaryData<SettlementDescription, IntData>
	{
		public SectorPopulationData()
			: base(0, (IPrimitiveSerializer<SettlementDescription>)null, (Func<SettlementDescription, IntData>)null)
		{
		}
	}
}
