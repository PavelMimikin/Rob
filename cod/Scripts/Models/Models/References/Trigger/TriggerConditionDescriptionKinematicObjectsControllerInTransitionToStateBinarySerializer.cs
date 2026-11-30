using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.KinematicObject;

namespace Models.References.Trigger
{
	public static class TriggerConditionDescriptionKinematicObjectsControllerInTransitionToStateBinarySerializer
	{
		public static void WriteTriggerConditionDescriptionKinematicObjectsControllerInTransitionToState(this IBinaryWriteStream stream0, TriggerConditionDescription.KinematicObjectsControllerInTransitionToState value)
		{
		}

		public static bool TryReadTriggerConditionDescriptionKinematicObjectsControllerInTransitionToState(this IBinaryReadStream stream0, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, out TriggerConditionDescription.KinematicObjectsControllerInTransitionToState value0)
		{
			value0 = null;
			return false;
		}
	}
}
