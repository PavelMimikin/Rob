using Framework.Core.BinaryStream;

namespace Models.References.Character.Customizer
{
	public static class CharacterBodyDescriptionBinarySerializer
	{
		public static void WriteCharacterBodyDescription(this IBinaryWriteStream stream0, CharacterBodyDescription value)
		{
		}

		public static bool TryReadCharacterBodyDescription(this IBinaryReadStream stream0, out CharacterBodyDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
