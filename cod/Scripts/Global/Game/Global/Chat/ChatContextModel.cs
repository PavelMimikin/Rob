namespace Game.Global.Chat
{
	public class ChatContextModel
	{
		public bool IsOpen { get; private set; }

		public ChatContext Context { get; private set; }

		public void Open(ChatContext context)
		{
		}

		public void Close()
		{
		}
	}
}
