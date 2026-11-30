using Framework.Core.BinaryStream;

namespace Models.References.Character
{
	public static class CharacterSpeedBinarySerializer
	{
		public static void WriteCharacterSpeed(this IBinaryWriteStream stream0, CharacterSpeed value)
		{
		}

		public static bool TryReadCharacterSpeed(this IBinaryReadStream stream0, out CharacterSpeed value0)
		{
			value0 = null;
			return false;
		}
	}
}
