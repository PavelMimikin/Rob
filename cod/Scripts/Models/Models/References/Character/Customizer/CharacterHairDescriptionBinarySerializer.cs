using Framework.Core.BinaryStream;

namespace Models.References.Character.Customizer
{
	public static class CharacterHairDescriptionBinarySerializer
	{
		public static void WriteCharacterHairDescription(this IBinaryWriteStream stream0, CharacterHairDescription value)
		{
		}

		public static bool TryReadCharacterHairDescription(this IBinaryReadStream stream0, out CharacterHairDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
