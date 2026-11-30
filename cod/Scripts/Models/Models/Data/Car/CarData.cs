using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Vehicle;
using Models.References.Battle;
using Models.References.Car;
using Models.References.ClanBattle;
using Models.References.Radio;
using Models.References.Vehicle.Seat;
using Models.References.Vehicle.Water;

namespace Models.Data.Car
{
	public class CarData : CompositeData
	{
		[CompilerGenerated]
		private readonly CarDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CParkingOverTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<Vector3> _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<Vector4> _003COrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<Vector3> _003CLinearVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<Vector3> _003CAngularVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarWheelData _003CFlWheel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarWheelData _003CFrWheel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarWheelData _003CBlWheel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarWheelData _003CBrWheel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<VehicleSeatSlotDescription, VehicleSeatData> _003CSeats_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarSteeringData _003CSteering_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHandBrake_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CBurnout_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<CarMoveInputDescription> _003CMoveInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarTransmissionData _003CTransmission_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsTrunkOpened_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsHoodOpened_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsWarped_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsSirenEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsStuckInSurface_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHasFreeCargoSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsHornEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHasCargo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsAvailableToFlip_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CEngineStateChangeOverTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CEngineActive_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsDrowned_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<VehicleWaterStateDescription> _003CWaterState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsUnowned_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003COwnerPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<PlayerRoleDescription> _003COwnerRole_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<RadioStationDescription> _003CRadioStation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CDirtLevel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanBattleTeamDescription> _003CClanBattleTeamOwner_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CSleepCounter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreachEntityData _003CTrunkBreachData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarUpgradesSlotsData _003CUpgradesSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsRented_003Ek__BackingField;

		public CarDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ParkingOverTs
		{
			[CompilerGenerated]
			get
			{
				return _003CParkingOverTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<Vector3> Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public IPrimitiveData<Vector4> Orientation
		{
			[CompilerGenerated]
			get
			{
				return _003COrientation_003Ek__BackingField;
			}
		}

		public IPrimitiveData<Vector3> LinearVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CLinearVelocity_003Ek__BackingField;
			}
		}

		public IPrimitiveData<Vector3> AngularVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CAngularVelocity_003Ek__BackingField;
			}
		}

		public CarWheelData FlWheel
		{
			[CompilerGenerated]
			get
			{
				return _003CFlWheel_003Ek__BackingField;
			}
		}

		public CarWheelData FrWheel
		{
			[CompilerGenerated]
			get
			{
				return _003CFrWheel_003Ek__BackingField;
			}
		}

		public CarWheelData BlWheel
		{
			[CompilerGenerated]
			get
			{
				return _003CBlWheel_003Ek__BackingField;
			}
		}

		public CarWheelData BrWheel
		{
			[CompilerGenerated]
			get
			{
				return _003CBrWheel_003Ek__BackingField;
			}
		}

		public ReferenceMapData<VehicleSeatSlotDescription, VehicleSeatData> Seats
		{
			[CompilerGenerated]
			get
			{
				return _003CSeats_003Ek__BackingField;
			}
		}

		public CarSteeringData Steering
		{
			[CompilerGenerated]
			get
			{
				return _003CSteering_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> HandBrake
		{
			[CompilerGenerated]
			get
			{
				return _003CHandBrake_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> Burnout
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnout_003Ek__BackingField;
			}
		}

		public IPrimitiveData<CarMoveInputDescription> MoveInput
		{
			[CompilerGenerated]
			get
			{
				return _003CMoveInput_003Ek__BackingField;
			}
		}

		public CarTransmissionData Transmission
		{
			[CompilerGenerated]
			get
			{
				return _003CTransmission_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsTrunkOpened
		{
			[CompilerGenerated]
			get
			{
				return _003CIsTrunkOpened_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsHoodOpened
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHoodOpened_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsWarped
		{
			[CompilerGenerated]
			get
			{
				return _003CIsWarped_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsSirenEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSirenEnabled_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsStuckInSurface
		{
			[CompilerGenerated]
			get
			{
				return _003CIsStuckInSurface_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> HasFreeCargoSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CHasFreeCargoSlot_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsHornEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHornEnabled_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> HasCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CHasCargo_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsAvailableToFlip
		{
			[CompilerGenerated]
			get
			{
				return _003CIsAvailableToFlip_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> EngineStateChangeOverTs
		{
			[CompilerGenerated]
			get
			{
				return _003CEngineStateChangeOverTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> EngineActive
		{
			[CompilerGenerated]
			get
			{
				return _003CEngineActive_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsDrowned
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDrowned_003Ek__BackingField;
			}
		}

		public IPrimitiveData<VehicleWaterStateDescription> WaterState
		{
			[CompilerGenerated]
			get
			{
				return _003CWaterState_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsUnowned
		{
			[CompilerGenerated]
			get
			{
				return _003CIsUnowned_003Ek__BackingField;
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

		public IPrimitiveData<PlayerRoleDescription> OwnerRole
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerRole_003Ek__BackingField;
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

		public IPrimitiveData<ClanBattleTeamDescription> ClanBattleTeamOwner
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleTeamOwner_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> SleepCounter
		{
			[CompilerGenerated]
			get
			{
				return _003CSleepCounter_003Ek__BackingField;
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

		public CarUpgradesSlotsData UpgradesSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgradesSlots_003Ek__BackingField;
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

		public CarData(CarDescription description)
		{
		}
	}
}
