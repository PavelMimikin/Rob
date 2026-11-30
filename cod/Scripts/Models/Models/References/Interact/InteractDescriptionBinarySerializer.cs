using Framework.Core.BinaryStream;

namespace Models.References.Interact
{
	public static class InteractDescriptionBinarySerializer
	{
		public static void WriteInteractDescription(this IBinaryWriteStream stream, InteractDescription value)
		{
		}

		public static bool TryReadInteractDescription(this IBinaryReadStream stream, out InteractDescription value)
		{
			value = null;
			return false;
		}
	}
}
