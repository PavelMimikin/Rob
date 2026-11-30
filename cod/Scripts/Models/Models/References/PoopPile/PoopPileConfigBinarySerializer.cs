using Framework.Core.BinaryStream;

namespace Models.References.PoopPile
{
	public static class PoopPileConfigBinarySerializer
	{
		public static void WritePoopPileConfig(this IBinaryWriteStream stream0, PoopPileConfig value)
		{
		}

		public static bool TryReadPoopPileConfig(this IBinaryReadStream stream0, out PoopPileConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
