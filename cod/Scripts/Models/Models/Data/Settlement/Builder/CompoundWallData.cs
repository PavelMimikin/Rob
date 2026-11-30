using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Door;

namespace Models.Data.Settlement.Builder
{
	public class CompoundWallData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsBlockingColliderActive_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<CompoundWallDoorSlotDescription, BuilderDoorData> _003CDoors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimestampData _003CRaidLockTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BoolData _003CIsRaided_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BoolData _003CIsDefenseBlockSlotsEmpty_003Ek__BackingField;

		public IPrimitiveData<bool> IsBlockingColliderActive
		{
			[CompilerGenerated]
			get
			{
				return _003CIsBlockingColliderActive_003Ek__BackingField;
			}
		}

		public ReferenceMapData<CompoundWallDoorSlotDescription, BuilderDoorData> Doors
		{
			[CompilerGenerated]
			get
			{
				return _003CDoors_003Ek__BackingField;
			}
		}

		public TimestampData RaidLockTs
		{
			[CompilerGenerated]
			get
			{
				return _003CRaidLockTs_003Ek__BackingField;
			}
		}

		public BoolData IsRaided
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRaided_003Ek__BackingField;
			}
		}

		public BoolData IsDefenseBlockSlotsEmpty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDefenseBlockSlotsEmpty_003Ek__BackingField;
			}
		}

		public CompoundWallData(DatabaseCompoundWallData data)
		{
		}
	}
}
