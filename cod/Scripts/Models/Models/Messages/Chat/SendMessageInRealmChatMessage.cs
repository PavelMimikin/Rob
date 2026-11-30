namespace Models.Messages.Chat
{
	public class SendMessageInRealmChatMessage : SendMessageInChatMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public SendMessageInRealmChatMessage(string message)
			: base(null)
		{
		}

		public SendMessageInRealmChatMessage()
			: base(null)
		{
		}
	}
}
