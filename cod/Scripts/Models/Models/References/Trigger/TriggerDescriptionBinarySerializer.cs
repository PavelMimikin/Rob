using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.KinematicObject;
using Models.References.Vehicle;

namespace Models.References.Trigger
{
	public static class TriggerDescriptionBinarySerializer
	{
		public static void WriteTriggerDescription(this IBinaryWriteStream stream0, TriggerDescription value)
		{
		}

		public static bool TryReadTriggerDescription(this IBinaryReadStream stream0, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, ReadOnlyEnum<VehicleTypeDescription> VehicleTypeDescriptionEnum, out TriggerDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
