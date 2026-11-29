using Framework.Replication.Enum;
using Models.References.Helicopter;
using Models.References.Vehicle;
using Models.References.Vehicle.Seat;
using Models.References.Vehicle.Water;

namespace Models.ReferencesProject.Descriptions.Helicopter;

public static class HelicopterDescriptions
{
	private static readonly Enum<HelicopterDescription> _enum;

	public static ReadOnlyEnum<HelicopterDescription> Enum => null;

	public static HelicopterDescription RomanovR8_1 { get; }

	public static HelicopterDescription RomanovR8_2 { get; }

	public static HelicopterDescription RomanovR8_3 { get; }

	public static HelicopterDescription RomanovR8_4 { get; }

	public static HelicopterDescription RomanovR8_5 { get; }

	private static HelicopterDescription New(string id, VehicleSeatsDescription seatsDescription, VehicleCollidersDescription collidersDescription, HelicopterRotorsDescription rotorsDescription, HelicopterPhysicsDescription physicsDescription, VehicleInteractDescription interact, VehicleGroupType groupType, HelicopterHandlingDescription handling, HelicopterSlotDescription helicopterSlot, bool availableOnStart, int cryptoCoinsPrice, int imprisonmentYearsRequired, HelicopterWheelsBaseDescription wheelsBase, VehicleSuspensionDescription suspension, HelicopterChassisDescription chassis, HelicopterInteractionPointsDescription interactionPointsDescription, VehicleDrownPointsDescription drownPoints, bool isHidden, VehicleEngineDescription engine, int compensationCryptoCoins = 0)
	{
		return null;
	}
}
