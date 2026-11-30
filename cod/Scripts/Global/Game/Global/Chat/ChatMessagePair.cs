using Content.Disposable;

namespace Game.Global.Chat
{
	public struct ChatMessagePair
	{
		public ChatMessageModel Model;

		public IDisposableContent<ChatMessageView> View;
	}
}
