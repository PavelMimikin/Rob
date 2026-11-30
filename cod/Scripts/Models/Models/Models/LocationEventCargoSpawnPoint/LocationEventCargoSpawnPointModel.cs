using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.Cargo;

namespace Models.Models.LocationEventCargoSpawnPoint
{
	public class LocationEventCargoSpawnPointModel
	{
		private readonly IPrimitiveData<bool> _isActive;

		private readonly IPrimitiveData<bool> _isOpened;

		[CompilerGenerated]
		private readonly LocationEventCargoSpawnPointDescription _003CDescription_003Ek__BackingField;

		public LocationEventCargoSpawnPointDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public bool IsOpened
		{
			get
			{
				return false;
			}
		}

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public LocationEventCargoSpawnPointModel(LocationEventCargoData data)
		{
		}

		public void SetActive()
		{
		}

		public void Take()
		{
		}

		public void Reset()
		{
		}
	}
}
