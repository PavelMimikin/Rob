using Core.Updater;

namespace Game.Global.Chat
{
	public class DataChatMessageSourceUpdater : IUpdater
	{
		private readonly IUpdatedChatMessageSource _source;

		public DataChatMessageSourceUpdater(IUpdatedChatMessageSource source)
		{
		}

		public void Update()
		{
		}
	}
}
