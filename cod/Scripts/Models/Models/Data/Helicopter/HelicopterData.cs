using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Vehicle;
using Models.References.Battle;
using Models.References.ClanBattle;
using Models.References.Helicopter;
using Models.References.Radio;
using Models.References.Vehicle.Seat;
using Models.References.Vehicle.Water;

namespace Models.Data.Helicopter
{
	public class HelicopterData : CompositeData
	{
		[CompilerGenerated]
		private readonly HelicopterDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<Vector3> _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<Vector4> _003COrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<Vector3> _003CLinearVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<Vector3> _003CAngularVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterWheelData _003CFlWheel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterWheelData _003CFrWheel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterWheelData _003CBlWheel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterWheelData _003CBrWheel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<VehicleSeatSlotDescription, VehicleSeatData> _003CSeats_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CThrustInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CTiltAroundXInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CTiltAroundZInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CRotationInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsWarped_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsUnowned_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003COwnerPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<PlayerRoleDescription> _003COwnerRole_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CEngineStateChangeOverTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CEngineActive_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHasFreeCargoSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHasCargo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsTrunkOpened_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsDrowned_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<VehicleWaterStateDescription> _003CWaterState_003Ek__BackingField;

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
		private readonly IPrimitiveData<bool> _003CIsRented_003Ek__BackingField;

		public HelicopterDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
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

		public HelicopterWheelData FlWheel
		{
			[CompilerGenerated]
			get
			{
				return _003CFlWheel_003Ek__BackingField;
			}
		}

		public HelicopterWheelData FrWheel
		{
			[CompilerGenerated]
			get
			{
				return _003CFrWheel_003Ek__BackingField;
			}
		}

		public HelicopterWheelData BlWheel
		{
			[CompilerGenerated]
			get
			{
				return _003CBlWheel_003Ek__BackingField;
			}
		}

		public HelicopterWheelData BrWheel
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

		public IPrimitiveData<int> ThrustInput
		{
			[CompilerGenerated]
			get
			{
				return _003CThrustInput_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> TiltAroundXInput
		{
			[CompilerGenerated]
			get
			{
				return _003CTiltAroundXInput_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> TiltAroundZInput
		{
			[CompilerGenerated]
			get
			{
				return _003CTiltAroundZInput_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> RotationInput
		{
			[CompilerGenerated]
			get
			{
				return _003CRotationInput_003Ek__BackingField;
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

		public IPrimitiveData<bool> HasFreeCargoSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CHasFreeCargoSlot_003Ek__BackingField;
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

		public IPrimitiveData<bool> IsTrunkOpened
		{
			[CompilerGenerated]
			get
			{
				return _003CIsTrunkOpened_003Ek__BackingField;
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

		public IPrimitiveData<bool> IsRented
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRented_003Ek__BackingField;
			}
		}

		public HelicopterData(HelicopterDescription description)
		{
		}
	}
}
