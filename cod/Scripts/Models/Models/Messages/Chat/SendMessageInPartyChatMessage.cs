namespace Models.Messages.Chat
{
	public class SendMessageInPartyChatMessage : SendMessageInChatMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public SendMessageInPartyChatMessage(string message)
			: base(null)
		{
		}

		public SendMessageInPartyChatMessage()
			: base(null)
		{
		}
	}
}
