using Framework.Core.BinaryStream;

namespace Models.References.Character.Customizer
{
	public static class CharacterKeychainDescriptionBinarySerializer
	{
		public static void WriteCharacterKeychainDescription(this IBinaryWriteStream stream0, CharacterKeychainDescription value)
		{
		}

		public static bool TryReadCharacterKeychainDescription(this IBinaryReadStream stream0, out CharacterKeychainDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
