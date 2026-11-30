using Framework.Core.BinaryStream;

namespace Models.References.Nickname
{
	public static class NicknameConfigBinarySerializer
	{
		public static void WriteNicknameConfig(this IBinaryWriteStream stream0, NicknameConfig value)
		{
		}

		public static bool TryReadNicknameConfig(this IBinaryReadStream stream0, out NicknameConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
