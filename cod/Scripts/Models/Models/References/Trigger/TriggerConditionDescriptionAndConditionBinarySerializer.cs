using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.KinematicObject;
using Models.References.Vehicle;

namespace Models.References.Trigger
{
	public static class TriggerConditionDescriptionAndConditionBinarySerializer
	{
		public static void WriteTriggerConditionDescriptionAndCondition(this IBinaryWriteStream stream0, TriggerConditionDescription.AndCondition value)
		{
		}

		public static bool TryReadTriggerConditionDescriptionAndCondition(this IBinaryReadStream stream0, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, ReadOnlyEnum<VehicleTypeDescription> VehicleTypeDescriptionEnum, out TriggerConditionDescription.AndCondition value0)
		{
			value0 = null;
			return false;
		}
	}
}
