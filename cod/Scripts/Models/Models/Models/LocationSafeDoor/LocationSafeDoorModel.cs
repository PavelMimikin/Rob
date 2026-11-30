using Framework.Replication.Data.Primitive;

namespace Models.Models.LocationSafeDoor
{
	public class LocationSafeDoorModel
	{
		private readonly IPrimitiveData<bool> _isSafeDoorUnlockInProcessData;

		private readonly IPrimitiveData<bool> _isSafeDoorUnlockedData;

		public bool IsUnlocked
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsUnlockInProcess
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public LocationSafeDoorModel(IPrimitiveData<bool> isSafeDoorUnlockInProcessData, IPrimitiveData<bool> isSafeDoorUnlockedData)
		{
		}
	}
}
