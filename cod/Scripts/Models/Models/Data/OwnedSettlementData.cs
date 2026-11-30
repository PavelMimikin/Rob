using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Realm;

namespace Models.Data
{
	public class OwnedSettlementData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<SectorDescription> _003CSector_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SettlementDescription> _003CSettlement_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CTaxStartTs_003Ek__BackingField;

		public IPrimitiveData<SectorDescription> Sector
		{
			[CompilerGenerated]
			get
			{
				return _003CSector_003Ek__BackingField;
			}
		}

		public IPrimitiveData<SettlementDescription> Settlement
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlement_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> TaxStartTs
		{
			[CompilerGenerated]
			get
			{
				return _003CTaxStartTs_003Ek__BackingField;
			}
		}
	}
}
