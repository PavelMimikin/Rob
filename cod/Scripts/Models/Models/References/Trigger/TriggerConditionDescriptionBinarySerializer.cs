using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.KinematicObject;
using Models.References.Vehicle;

namespace Models.References.Trigger
{
	public static class TriggerConditionDescriptionBinarySerializer
	{
		public static void WriteTriggerConditionDescription(this IBinaryWriteStream stream, TriggerConditionDescription value)
		{
		}

		public static bool TryReadTriggerConditionDescription(this IBinaryReadStream stream, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, ReadOnlyEnum<VehicleTypeDescription> VehicleTypeDescriptionEnum, out TriggerConditionDescription value)
		{
			value = null;
			return false;
		}
	}
}
