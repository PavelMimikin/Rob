namespace Models.Messages.Chat
{
	public class SendMessageInCopsChatMessage : SendMessageInChatMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public SendMessageInCopsChatMessage(string message)
			: base(null)
		{
		}

		public SendMessageInCopsChatMessage()
			: base(null)
		{
		}
	}
}
