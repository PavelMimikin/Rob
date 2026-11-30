using Framework.Core.BinaryStream;

namespace Models.References.Shelving
{
	public static class ShelvingSlotDescriptionBinarySerializer
	{
		public static void WriteShelvingSlotDescription(this IBinaryWriteStream stream0, ShelvingSlotDescription value)
		{
		}

		public static bool TryReadShelvingSlotDescription(this IBinaryReadStream stream0, out ShelvingSlotDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
