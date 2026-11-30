using Framework.Core.BinaryStream;

namespace Models.References.CharacterLaundering
{
	public static class CharacterLaunderingConfigBinarySerializer
	{
		public static void WriteCharacterLaunderingConfig(this IBinaryWriteStream stream0, CharacterLaunderingConfig value)
		{
		}

		public static bool TryReadCharacterLaunderingConfig(this IBinaryReadStream stream0, out CharacterLaunderingConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
