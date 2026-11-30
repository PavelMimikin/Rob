using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Data.Settlement.Doors;
using Models.References.Door;

namespace Models.Data
{
	public class BuilderDoorData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<DoorStateDescription> _003CState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CLastStateChangeTs_003Ek__BackingField;

		public IPrimitiveData<DoorStateDescription> State
		{
			[CompilerGenerated]
			get
			{
				return _003CState_003Ek__BackingField;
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

		public BuilderDoorData(DatabaseDoorData data)
		{
		}
	}
}
