using Framework.Core.BinaryStream;

namespace Models.References.Character.Customizer
{
	public static class CharacterBagDescriptionBinarySerializer
	{
		public static void WriteCharacterBagDescription(this IBinaryWriteStream stream0, CharacterBagDescription value)
		{
		}

		public static bool TryReadCharacterBagDescription(this IBinaryReadStream stream0, out CharacterBagDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
