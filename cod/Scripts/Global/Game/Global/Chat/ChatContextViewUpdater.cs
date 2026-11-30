using Core.Updater;

namespace Game.Global.Chat
{
	public class ChatContextViewUpdater : IUpdater
	{
		private readonly ChatContextView _view;

		private readonly ChatContextModel _contextModel;

		public ChatContextViewUpdater(ChatContextView view, ChatContextModel contextModel)
		{
		}

		public void Update()
		{
		}
	}
}
