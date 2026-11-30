using Framework.Core.BinaryStream;

namespace Models.References.Character
{
	public static class CharacterInterruptionConfigBinarySerializer
	{
		public static void WriteCharacterInterruptionConfig(this IBinaryWriteStream stream0, CharacterInterruptionConfig value)
		{
		}

		public static bool TryReadCharacterInterruptionConfig(this IBinaryReadStream stream0, out CharacterInterruptionConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
