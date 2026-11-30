using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Data.Car;
using Models.References.Car;
using Models.References.Helicopter;
using Models.References.Radio;

namespace Models.Data.Vehicle
{
	public class GlobalMapVehicleData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<CarDescription> _003CCar_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<HelicopterDescription> _003CHelicopter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsRented_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003COwnerPrivateId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003COwnerPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003COwnerNickname_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003COwnerClanTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleTrunkData _003CVehicleTrunk_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<RadioStationDescription> _003CRadioStation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CDirtLevel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreachEntityData _003CTrunkBreachData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarUpgradesSlotsData _003CCarUpgradesSlots_003Ek__BackingField;

		public IPrimitiveData<CarDescription> Car
		{
			[CompilerGenerated]
			get
			{
				return _003CCar_003Ek__BackingField;
			}
		}

		public IPrimitiveData<HelicopterDescription> Helicopter
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopter_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsRented
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRented_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> OwnerPrivateId
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerPrivateId_003Ek__BackingField;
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

		public IPrimitiveData<string> OwnerClanTag
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerClanTag_003Ek__BackingField;
			}
		}

		public VehicleTrunkData VehicleTrunk
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleTrunk_003Ek__BackingField;
			}
		}

		public IPrimitiveData<RadioStationDescription> RadioStation
		{
			[CompilerGenerated]
			get
			{
				return _003CRadioStation_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> DirtLevel
		{
			[CompilerGenerated]
			get
			{
				return _003CDirtLevel_003Ek__BackingField;
			}
		}

		public BreachEntityData TrunkBreachData
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkBreachData_003Ek__BackingField;
			}
		}

		public CarUpgradesSlotsData CarUpgradesSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CCarUpgradesSlots_003Ek__BackingField;
			}
		}
	}
}
