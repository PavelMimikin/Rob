using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.Door;
using Models.Models.LocationDoorDestroy;
using Models.Models.LocationDoorInitialize;
using Models.Models.PrimitiveModel;
using Models.References.Container;
using Models.References.Door;

namespace Models.Models.LocationDoor
{
	public class LocationDoorModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationDoorInitializeModel _003CInitialize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationDoorDestroyModel _003CDestroy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<UnlockStateDescription> _003CUnlockState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationDoorDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DoorModel _003CDoorModel_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public LocationDoorInitializeModel Initialize
		{
			[CompilerGenerated]
			get
			{
				return _003CInitialize_003Ek__BackingField;
			}
		}

		public LocationDoorDestroyModel Destroy
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroy_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<UnlockStateDescription> UnlockState
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockState_003Ek__BackingField;
			}
		}

		public LocationDoorDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public DoorModel DoorModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorModel_003Ek__BackingField;
			}
		}

		public LocationDoorModel(int id, LocationDoorDescription locationDoorDescription, LocationDoorData data)
		{
		}
	}
}
