using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.PrimitiveSerializer;
using Models.References.BattlePass;

namespace Models.Data.BattlePass
{
	public class BattlePassesData : DictionaryData<BattlePassDescription, BattlePassData>
	{
		public BattlePassesData()
			: base(0, (IPrimitiveSerializer<BattlePassDescription>)null, (Func<BattlePassDescription, BattlePassData>)null)
		{
		}
	}
}
