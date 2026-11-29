namespace Models.Messages.Chat;

public class SendMessageInCopsChatMessage : SendMessageInChatMessage
{
	public override string Type => null;

	public SendMessageInCopsChatMessage(string message)
		: base(null)
	{
	}

	public SendMessageInCopsChatMessage()
		: base(null)
	{
	}
}
