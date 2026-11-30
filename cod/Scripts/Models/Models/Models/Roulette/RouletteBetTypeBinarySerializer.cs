using Framework.Core.BinaryStream;

namespace Models.Models.Roulette
{
	public static class RouletteBetTypeBinarySerializer
	{
		public static void WriteRouletteBetType(this IBinaryWriteStream stream, RouletteBetType value)
		{
		}

		public static bool TryReadRouletteBetType(this IBinaryReadStream stream, out RouletteBetType value)
		{
			value = default(RouletteBetType);
			return false;
		}
	}
}
