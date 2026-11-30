using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.PrimitiveSerializer;
using Models.References;

namespace Models.Data.RealmInfo.OwnedSettlements
{
	public class SectorOwnedSettlementsData : DictionaryData<SettlementDescription, OwnedSettlementData>
	{
		public SectorOwnedSettlementsData()
			: base(0, (IPrimitiveSerializer<SettlementDescription>)null, (Func<SettlementDescription, OwnedSettlementData>)null)
		{
		}
	}
}
