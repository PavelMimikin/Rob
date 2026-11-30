using Framework.Replication.Data.Primitive;

namespace Models.Messages.Chat
{
	public class SendMessageInPrivateChatMessage : SendMessageInChatMessage
	{
		private readonly IPrimitiveData<long> _publicId;

		public long PublicId
		{
			get
			{
				return 0L;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public SendMessageInPrivateChatMessage(long publicId, string message)
			: base(null)
		{
		}

		public SendMessageInPrivateChatMessage()
			: base(null)
		{
		}

		private void AddProperties()
		{
		}
	}
}
