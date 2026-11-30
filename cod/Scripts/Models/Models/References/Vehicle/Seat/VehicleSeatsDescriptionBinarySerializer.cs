using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Vehicle.Seat
{
	public static class VehicleSeatsDescriptionBinarySerializer
	{
		public static void WriteVehicleSeatsDescription(this IBinaryWriteStream stream0, VehicleSeatsDescription value)
		{
		}

		public static bool TryReadVehicleSeatsDescription(this IBinaryReadStream stream0, ReadOnlyEnum<VehicleSeatSlotDescription> VehicleSeatSlotDescriptionEnum, ReadOnlyEnum<VehicleSeatTypeDescription> VehicleSeatTypeDescriptionEnum, out VehicleSeatsDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<VehicleSeatSlotDescription> VehicleSeatSlotDescriptionEnum, out Lazy<Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
