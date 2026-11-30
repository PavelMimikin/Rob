using Framework.Core.BinaryStream;

namespace Models.References.Character.Customizer
{
	public static class CharacterHeadDescriptionBinarySerializer
	{
		public static void WriteCharacterHeadDescription(this IBinaryWriteStream stream0, CharacterHeadDescription value)
		{
		}

		public static bool TryReadCharacterHeadDescription(this IBinaryReadStream stream0, out CharacterHeadDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
