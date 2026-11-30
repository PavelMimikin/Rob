using Framework.Core.BinaryStream;

namespace Models.References.Trigger
{
	public static class TriggerActionDescriptionSequenceBinarySerializer
	{
		public static void WriteTriggerActionDescriptionSequence(this IBinaryWriteStream stream0, TriggerActionDescription.Sequence value)
		{
		}

		public static bool TryReadTriggerActionDescriptionSequence(this IBinaryReadStream stream0, out TriggerActionDescription.Sequence value0)
		{
			value0 = null;
			return false;
		}
	}
}
