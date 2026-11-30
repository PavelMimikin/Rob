using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.References.Character;

namespace Models.References.Vehicle.Seat
{
	public class VehicleSeatTypeDescription : EnumItem
	{
		private static readonly Enum<VehicleSeatTypeDescription> _enum;

		[CompilerGenerated]
		private readonly BattleCharacterAnimatorStateDescription _003CDriverCharacterAnimatorState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterAnimatorStateDescription _003CDriverStartingEngineCharacterAnimatorState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterAnimatorStateDescription _003CPassengerCharacterAnimatorState_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly VehicleSeatTypeDescription _003CDefaultCar_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly VehicleSeatTypeDescription _003CDefaultHelicopter_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly VehicleSeatTypeDescription _003CSportCar_003Ek__BackingField;

		public static ReadOnlyEnum<VehicleSeatTypeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public BattleCharacterAnimatorStateDescription DriverCharacterAnimatorState
		{
			[CompilerGenerated]
			get
			{
				return _003CDriverCharacterAnimatorState_003Ek__BackingField;
			}
		}

		public BattleCharacterAnimatorStateDescription DriverStartingEngineCharacterAnimatorState
		{
			[CompilerGenerated]
			get
			{
				return _003CDriverStartingEngineCharacterAnimatorState_003Ek__BackingField;
			}
		}

		public BattleCharacterAnimatorStateDescription PassengerCharacterAnimatorState
		{
			[CompilerGenerated]
			get
			{
				return _003CPassengerCharacterAnimatorState_003Ek__BackingField;
			}
		}

		public static VehicleSeatTypeDescription DefaultCar
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultCar_003Ek__BackingField;
			}
		}

		public static VehicleSeatTypeDescription DefaultHelicopter
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultHelicopter_003Ek__BackingField;
			}
		}

		public static VehicleSeatTypeDescription SportCar
		{
			[CompilerGenerated]
			get
			{
				return _003CSportCar_003Ek__BackingField;
			}
		}

		private VehicleSeatTypeDescription(string id, BattleCharacterAnimatorStateDescription driverCharacterAnimatorState, BattleCharacterAnimatorStateDescription passengerCharacterAnimatorState, BattleCharacterAnimatorStateDescription driverStartingEngineCharacterAnimatorState)
			: base(null, 0)
		{
		}
	}
}
