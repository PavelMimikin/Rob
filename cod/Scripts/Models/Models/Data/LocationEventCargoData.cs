using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Cargo;

namespace Models.Data
{
	public class LocationEventCargoData : CompositeData
	{
		[CompilerGenerated]
		private readonly LocationEventCargoSpawnPointDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsActive_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsOpened_003Ek__BackingField;

		public LocationEventCargoSpawnPointDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsActive
		{
			[CompilerGenerated]
			get
			{
				return _003CIsActive_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsOpened
		{
			[CompilerGenerated]
			get
			{
				return _003CIsOpened_003Ek__BackingField;
			}
		}

		public LocationEventCargoData(LocationEventCargoSpawnPointDescription description)
		{
		}
	}
}
