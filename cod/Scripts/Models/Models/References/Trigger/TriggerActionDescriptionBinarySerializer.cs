using Framework.Core.BinaryStream;

namespace Models.References.Trigger
{
	public static class TriggerActionDescriptionBinarySerializer
	{
		public static void WriteTriggerActionDescription(this IBinaryWriteStream stream, TriggerActionDescription value)
		{
		}

		public static bool TryReadTriggerActionDescription(this IBinaryReadStream stream, out TriggerActionDescription value)
		{
			value = null;
			return false;
		}
	}
}
