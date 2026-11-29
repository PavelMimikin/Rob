using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.References.Character;

namespace Models.References.Vehicle.Seat;

public class VehicleSeatTypeDescription : EnumItem
{
	private static readonly Enum<VehicleSeatTypeDescription> _enum;

	public static ReadOnlyEnum<VehicleSeatTypeDescription> Enum => null;

	public BattleCharacterAnimatorStateDescription DriverCharacterAnimatorState { get; }

	public BattleCharacterAnimatorStateDescription DriverStartingEngineCharacterAnimatorState { get; }

	public BattleCharacterAnimatorStateDescription PassengerCharacterAnimatorState { get; }

	public static VehicleSeatTypeDescription DefaultCar { get; }

	public static VehicleSeatTypeDescription DefaultHelicopter { get; }

	public static VehicleSeatTypeDescription SportCar { get; }

	private VehicleSeatTypeDescription(string id, BattleCharacterAnimatorStateDescription driverCharacterAnimatorState, BattleCharacterAnimatorStateDescription passengerCharacterAnimatorState, BattleCharacterAnimatorStateDescription driverStartingEngineCharacterAnimatorState)
		: base(null, 0)
	{
	}
}
