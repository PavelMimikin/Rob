namespace Models.Messages.Chat
{
	public class SendMessageInLocationChatMessage : SendMessageInChatMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public SendMessageInLocationChatMessage(string message)
			: base(null)
		{
		}

		public SendMessageInLocationChatMessage()
			: base(null)
		{
		}
	}
}
