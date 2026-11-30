using Framework.Core.BinaryStream;

namespace Models.References.Trigger
{
	public static class TriggerEventDescriptionBinarySerializer
	{
		public static void WriteTriggerEventDescription(this IBinaryWriteStream stream, TriggerEventDescription value)
		{
		}

		public static bool TryReadTriggerEventDescription(this IBinaryReadStream stream, out TriggerEventDescription value)
		{
			value = null;
			return false;
		}
	}
}
