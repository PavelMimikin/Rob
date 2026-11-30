using Framework.Core.BinaryStream;

namespace Models.References.Trigger
{
	public static class TriggerConditionDescriptionNoConditionBinarySerializer
	{
		public static void WriteTriggerConditionDescriptionNoCondition(this IBinaryWriteStream stream0, TriggerConditionDescription.NoCondition value)
		{
		}

		public static bool TryReadTriggerConditionDescriptionNoCondition(this IBinaryReadStream stream0, out TriggerConditionDescription.NoCondition value0)
		{
			value0 = null;
			return false;
		}
	}
}
