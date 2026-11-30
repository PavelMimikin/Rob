using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Container;
using Models.References.Door;

namespace Models.Data
{
	public class LocationDoorData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<DoorStateDescription> _003CState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<UnlockStateDescription> _003CUnlockState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CLastStateChangeTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<DoorBreakableColliderDescription, IPrimitiveData<bool>> _003CBreakableCollidersBroken_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, BreakableColliderHitData> _003CBreakableCollidersHits_003Ek__BackingField;

		public IPrimitiveData<DoorStateDescription> State
		{
			[CompilerGenerated]
			get
			{
				return _003CState_003Ek__BackingField;
			}
		}

		public IPrimitiveData<UnlockStateDescription> UnlockState
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockState_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> LastStateChangeTs
		{
			[CompilerGenerated]
			get
			{
				return _003CLastStateChangeTs_003Ek__BackingField;
			}
		}

		public ReferenceMapData<DoorBreakableColliderDescription, IPrimitiveData<bool>> BreakableCollidersBroken
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakableCollidersBroken_003Ek__BackingField;
			}
		}

		public DictionaryData<int, BreakableColliderHitData> BreakableCollidersHits
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakableCollidersHits_003Ek__BackingField;
			}
		}

		public LocationDoorData(DoorDescription description)
		{
		}
	}
}
