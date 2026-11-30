using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.PrimitiveSerializer;
using Models.References.ClanBattle;

namespace Models.Data.RealmInfo.ClanConquestObjects
{
	public class RealmClanConquestObjectsData : DictionaryData<ClanConquestObjectTypeDescription, RealmClanConquestObjectData>
	{
		public RealmClanConquestObjectsData()
			: base(0, (IPrimitiveSerializer<ClanConquestObjectTypeDescription>)null, (Func<ClanConquestObjectTypeDescription, RealmClanConquestObjectData>)null)
		{
		}
	}
}
