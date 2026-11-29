namespace Models.Messages.Chat;

public class SendMessageInClanChatMessage : SendMessageInChatMessage
{
	public override string Type => null;

	public SendMessageInClanChatMessage(string message)
		: base(null)
	{
	}

	public SendMessageInClanChatMessage()
		: base(null)
	{
	}
}
