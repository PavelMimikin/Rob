namespace Game.Global.Chat;

public class ChatSourceSettings
{
	public ChatMessageComposition Composition { get; }

	public ChatMessageType Type { get; }

	public bool IsPrivate { get; }

	public ChatSourceSettings(ChatMessageComposition composition, ChatMessageType type, bool isPrivate)
	{
	}

	public bool HasFlag(ChatMessageComposition composition)
	{
		return false;
	}
}
