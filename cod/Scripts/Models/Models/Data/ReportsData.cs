using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class ReportsData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CSendReportExpiringResourceTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CSendReportExpiringResourceAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<long, IPrimitiveData<long>> _003CReportedPlayers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, IPrimitiveData<long>> _003CReportedSettlementNames_003Ek__BackingField;

		public IPrimitiveData<long> SendReportExpiringResourceTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSendReportExpiringResourceTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> SendReportExpiringResourceAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CSendReportExpiringResourceAmount_003Ek__BackingField;
			}
		}

		public DictionaryData<long, IPrimitiveData<long>> ReportedPlayers
		{
			[CompilerGenerated]
			get
			{
				return _003CReportedPlayers_003Ek__BackingField;
			}
		}

		public DictionaryData<int, IPrimitiveData<long>> ReportedSettlementNames
		{
			[CompilerGenerated]
			get
			{
				return _003CReportedSettlementNames_003Ek__BackingField;
			}
		}
	}
}
