using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Builder;

namespace Models.Data.Settlement
{
	public class SettlementPlotClientPartData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CLockedSpotIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsPlotUnderConstruction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsBlockingColliderActive_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<OutbuildingSlotDescription, PlotOutbuildingSlotClientData> _003COutbuildingSlots_003Ek__BackingField;

		public IPrimitiveData<int> LockedSpotIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CLockedSpotIndex_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsPlotUnderConstruction
		{
			[CompilerGenerated]
			get
			{
				return _003CIsPlotUnderConstruction_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsBlockingColliderActive
		{
			[CompilerGenerated]
			get
			{
				return _003CIsBlockingColliderActive_003Ek__BackingField;
			}
		}

		public ReferenceMapData<OutbuildingSlotDescription, PlotOutbuildingSlotClientData> OutbuildingSlots
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingSlots_003Ek__BackingField;
			}
		}
	}
}
