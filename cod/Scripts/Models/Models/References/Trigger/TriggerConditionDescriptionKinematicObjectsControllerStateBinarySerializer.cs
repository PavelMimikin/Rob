using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.KinematicObject;

namespace Models.References.Trigger
{
	public static class TriggerConditionDescriptionKinematicObjectsControllerStateBinarySerializer
	{
		public static void WriteTriggerConditionDescriptionKinematicObjectsControllerState(this IBinaryWriteStream stream0, TriggerConditionDescription.KinematicObjectsControllerState value)
		{
		}

		public static bool TryReadTriggerConditionDescriptionKinematicObjectsControllerState(this IBinaryReadStream stream0, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, out TriggerConditionDescription.KinematicObjectsControllerState value0)
		{
			value0 = null;
			return false;
		}
	}
}
