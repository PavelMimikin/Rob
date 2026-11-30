using Framework.Core.BinaryStream;

namespace Models.References.Tattoo
{
	public static class TattooDescriptionBinarySerializer
	{
		public static void WriteTattooDescription(this IBinaryWriteStream stream0, TattooDescription value)
		{
		}

		public static bool TryReadTattooDescription(this IBinaryReadStream stream0, out TattooDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
