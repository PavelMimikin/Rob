using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Cargo;
using Models.References.Location;

namespace Models.Data
{
	public class LocationEventData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<LocationEventDescription> _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CStartTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<LocationEventCargoSpawnPointDescription> _003CLocationEventCargo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CLocationEventContainerEntity_003Ek__BackingField;

		public IPrimitiveData<LocationEventDescription> Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> StartTs
		{
			[CompilerGenerated]
			get
			{
				return _003CStartTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<LocationEventCargoSpawnPointDescription> LocationEventCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationEventCargo_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> LocationEventContainerEntity
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationEventContainerEntity_003Ek__BackingField;
			}
		}

		public LocationEventData(LocationDescription location)
		{
		}
	}
}
