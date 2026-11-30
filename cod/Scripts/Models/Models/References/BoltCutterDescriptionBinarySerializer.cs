using Framework.Core.BinaryStream;

namespace Models.References
{
	public static class BoltCutterDescriptionBinarySerializer
	{
		public static void WriteBoltCutterDescription(this IBinaryWriteStream stream0, BoltCutterDescription value)
		{
		}

		public static bool TryReadBoltCutterDescription(this IBinaryReadStream stream0, out BoltCutterDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
