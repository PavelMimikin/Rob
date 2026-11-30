using Framework.Core.BinaryStream;

namespace Models.References.Chat
{
	public static class ChatConfigBinarySerializer
	{
		public static void WriteChatConfig(this IBinaryWriteStream stream0, ChatConfig value)
		{
		}

		public static bool TryReadChatConfig(this IBinaryReadStream stream0, out ChatConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
