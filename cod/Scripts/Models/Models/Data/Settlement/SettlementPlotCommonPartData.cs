using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Builder;

namespace Models.Data.Settlement
{
	public class SettlementPlotCommonPartData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CSpotIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsLocked_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsReservedForMove_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003COwnerPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003COwnerNickname_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003COwnerClanId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003COwnerClanName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003COwnerClanTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<MainBuildingDescription> _003CMainBuildingSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<CompoundWallDescription> _003CCompoundWallSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<OutbuildingSlotDescription, IPrimitiveData<OutbuildingDescription>> _003COutbuildingSlots_003Ek__BackingField;

		public IPrimitiveData<int> SpotIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CSpotIndex_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsLocked
		{
			[CompilerGenerated]
			get
			{
				return _003CIsLocked_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsReservedForMove
		{
			[CompilerGenerated]
			get
			{
				return _003CIsReservedForMove_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> OwnerPublicId
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerPublicId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> OwnerNickname
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerNickname_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> OwnerClanId
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerClanId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> OwnerClanName
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerClanName_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> OwnerClanTag
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerClanTag_003Ek__BackingField;
			}
		}

		public IPrimitiveData<MainBuildingDescription> MainBuildingSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingSlot_003Ek__BackingField;
			}
		}

		public IPrimitiveData<CompoundWallDescription> CompoundWallSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallSlot_003Ek__BackingField;
			}
		}

		public ReferenceMapData<OutbuildingSlotDescription, IPrimitiveData<OutbuildingDescription>> OutbuildingSlots
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingSlots_003Ek__BackingField;
			}
		}
	}
}
