using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.ReferenceMap;
using Models.References;

namespace Models.Data.Settlement
{
	public class SettlementData : CompositeData
	{
		[CompilerGenerated]
		private readonly SettlementCommonPartData _003CCommonPartData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<PlotSlotDescription, PlotSlotData> _003CSlots_003Ek__BackingField;

		public SettlementCommonPartData CommonPartData
		{
			[CompilerGenerated]
			get
			{
				return _003CCommonPartData_003Ek__BackingField;
			}
		}

		public ReferenceMapData<PlotSlotDescription, PlotSlotData> Slots
		{
			[CompilerGenerated]
			get
			{
				return _003CSlots_003Ek__BackingField;
			}
		}
	}
}
