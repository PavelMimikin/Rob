namespace Models.Messages.Chat;

public class SendMessageInLocationChatMessage : SendMessageInChatMessage
{
	public override string Type => null;

	public SendMessageInLocationChatMessage(string message)
		: base(null)
	{
	}

	public SendMessageInLocationChatMessage()
		: base(null)
	{
	}
}
