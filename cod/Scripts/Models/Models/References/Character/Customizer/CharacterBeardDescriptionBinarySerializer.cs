using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Character.Customizer
{
	public static class CharacterBeardDescriptionBinarySerializer
	{
		public static void WriteCharacterBeardDescription(this IBinaryWriteStream stream0, CharacterBeardDescription value)
		{
		}

		public static bool TryReadCharacterBeardDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CharacterSexDescription> CharacterSexDescriptionEnum, out CharacterBeardDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
