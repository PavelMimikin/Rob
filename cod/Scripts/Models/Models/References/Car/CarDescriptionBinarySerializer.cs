using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Car.Transmission;
using Models.References.Car.Upgrades;
using Models.References.Vehicle;
using Models.References.Vehicle.Seat;
using Models.References.Vehicle.Trunk;
using Models.References.Vehicle.Water;

namespace Models.References.Car
{
	public static class CarDescriptionBinarySerializer
	{
		public static void WriteCarDescription(this IBinaryWriteStream stream0, CarDescription value)
		{
		}

		public static bool TryReadCarDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CarBonnetToTrunkCollisionDescription> CarBonnetToTrunkCollisionDescriptionEnum, ReadOnlyEnum<CarBurnoutDescription> CarBurnoutDescriptionEnum, ReadOnlyEnum<CarHandlingDescription> CarHandlingDescriptionEnum, ReadOnlyEnum<CarInteractionPointsDescription> CarInteractionPointsDescriptionEnum, ReadOnlyEnum<CarPhysicsDescription> CarPhysicsDescriptionEnum, ReadOnlyEnum<CarPhysicsDragDescription> CarPhysicsDragDescriptionEnum, ReadOnlyEnum<CarSlotDescription> CarSlotDescriptionEnum, ReadOnlyEnum<CarSteeringDescription> CarSteeringDescriptionEnum, ReadOnlyEnum<CarTireFrictionDescription> CarTireFrictionDescriptionEnum, ReadOnlyEnum<CarTransmissionDescription> CarTransmissionDescriptionEnum, ReadOnlyEnum<CarUpgradesDescription> CarUpgradesDescriptionEnum, ReadOnlyEnum<CarWheelsBaseDescription> CarWheelsBaseDescriptionEnum, ReadOnlyEnum<PoliceCarTrunkDescription> PoliceCarTrunkDescriptionEnum, ReadOnlyEnum<VehicleCollidersDescription> VehicleCollidersDescriptionEnum, ReadOnlyEnum<VehicleDrownPointsDescription> VehicleDrownPointsDescriptionEnum, ReadOnlyEnum<VehicleEngineDescription> VehicleEngineDescriptionEnum, ReadOnlyEnum<VehicleInteractDescription> VehicleInteractDescriptionEnum, ReadOnlyEnum<VehicleSeatsDescription> VehicleSeatsDescriptionEnum, ReadOnlyEnum<VehicleSuspensionDescription> VehicleSuspensionDescriptionEnum, out CarDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
