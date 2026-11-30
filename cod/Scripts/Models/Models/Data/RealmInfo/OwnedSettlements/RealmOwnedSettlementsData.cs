using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.PrimitiveSerializer;
using Models.References.Realm;

namespace Models.Data.RealmInfo.OwnedSettlements
{
	public class RealmOwnedSettlementsData : DictionaryData<SectorDescription, SectorOwnedSettlementsData>
	{
		public RealmOwnedSettlementsData()
			: base(0, (IPrimitiveSerializer<SectorDescription>)null, (Func<SectorDescription, SectorOwnedSettlementsData>)null)
		{
		}
	}
}
