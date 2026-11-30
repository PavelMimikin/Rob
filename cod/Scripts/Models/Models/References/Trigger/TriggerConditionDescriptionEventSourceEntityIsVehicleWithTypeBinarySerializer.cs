using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Vehicle;

namespace Models.References.Trigger
{
	public static class TriggerConditionDescriptionEventSourceEntityIsVehicleWithTypeBinarySerializer
	{
		public static void WriteTriggerConditionDescriptionEventSourceEntityIsVehicleWithType(this IBinaryWriteStream stream0, TriggerConditionDescription.EventSourceEntityIsVehicleWithType value)
		{
		}

		public static bool TryReadTriggerConditionDescriptionEventSourceEntityIsVehicleWithType(this IBinaryReadStream stream0, ReadOnlyEnum<VehicleTypeDescription> VehicleTypeDescriptionEnum, out TriggerConditionDescription.EventSourceEntityIsVehicleWithType value0)
		{
			value0 = null;
			return false;
		}
	}
}
