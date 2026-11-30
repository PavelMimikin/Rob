using System;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Vehicle;
using Models.References.Vehicle.Seat;
using Models.References.Vehicle.Water;

namespace Models.References.Helicopter
{
	public static class HelicopterDescriptionBinarySerializer
	{
		public static void WriteHelicopterDescription(this IBinaryWriteStream stream0, HelicopterDescription value)
		{
		}

		public static bool TryReadHelicopterDescription(this IBinaryReadStream stream0, ReadOnlyEnum<HelicopterChassisDescription> HelicopterChassisDescriptionEnum, ReadOnlyEnum<HelicopterHandlingDescription> HelicopterHandlingDescriptionEnum, ReadOnlyEnum<HelicopterInteractionPointsDescription> HelicopterInteractionPointsDescriptionEnum, ReadOnlyEnum<HelicopterPhysicsDescription> HelicopterPhysicsDescriptionEnum, ReadOnlyEnum<HelicopterRotorsDescription> HelicopterRotorsDescriptionEnum, ReadOnlyEnum<HelicopterSlotDescription> HelicopterSlotDescriptionEnum, ReadOnlyEnum<HelicopterWheelsBaseDescription> HelicopterWheelsBaseDescriptionEnum, ReadOnlyEnum<VehicleCollidersDescription> VehicleCollidersDescriptionEnum, ReadOnlyEnum<VehicleDrownPointsDescription> VehicleDrownPointsDescriptionEnum, ReadOnlyEnum<VehicleEngineDescription> VehicleEngineDescriptionEnum, ReadOnlyEnum<VehicleInteractDescription> VehicleInteractDescriptionEnum, ReadOnlyEnum<VehicleSeatsDescription> VehicleSeatsDescriptionEnum, ReadOnlyEnum<VehicleSuspensionDescription> VehicleSuspensionDescriptionEnum, out HelicopterDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<VehicleSeatsDescription> VehicleSeatsDescriptionEnum, out Lazy<VehicleSeatsDescription> value0)
		{
			value0 = null;
			return false;
		}
	}
}
