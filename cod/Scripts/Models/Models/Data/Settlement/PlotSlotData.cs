using System.Runtime.CompilerServices;
using Framework.Replication.Data;

namespace Models.Data.Settlement
{
	public class PlotSlotData : CompositeData
	{
		[CompilerGenerated]
		private readonly SettlementPlotCommonPartData _003CCommonPartData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SettlementPlotClientPartData _003CClientPartData_003Ek__BackingField;

		public SettlementPlotCommonPartData CommonPartData
		{
			[CompilerGenerated]
			get
			{
				return _003CCommonPartData_003Ek__BackingField;
			}
		}

		public SettlementPlotClientPartData ClientPartData
		{
			[CompilerGenerated]
			get
			{
				return _003CClientPartData_003Ek__BackingField;
			}
		}
	}
}
