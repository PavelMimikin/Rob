using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.PrimitiveSerializer;
using Models.References.Realm;

namespace Models.Data.RealmInfo.RealmPopulation
{
	public class RealmPopulationData : DictionaryData<SectorDescription, SectorPopulationData>
	{
		public RealmPopulationData()
			: base(0, (IPrimitiveSerializer<SectorDescription>)null, (Func<SectorDescription, SectorPopulationData>)null)
		{
		}
	}
}
