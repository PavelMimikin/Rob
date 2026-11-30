using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.ReferenceMap;
using Models.Data;
using Models.References;
using Models.References.Realm;

namespace Game.Global.PlayerPrefsFile
{
	public class TaxCollectionPrefsData : CompositeData
	{
		[CompilerGenerated]
		private readonly ReferenceMapData<SectorDescription, ReferenceMapData<SettlementDescription, TimestampData>> _003CTaxSettlementCooldownEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimestampData _003CTaxClanCooldownEndTs_003Ek__BackingField;

		public ReferenceMapData<SectorDescription, ReferenceMapData<SettlementDescription, TimestampData>> TaxSettlementCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CTaxSettlementCooldownEndTs_003Ek__BackingField;
			}
		}

		public TimestampData TaxClanCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CTaxClanCooldownEndTs_003Ek__BackingField;
			}
		}
	}
}
