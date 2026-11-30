using ClientCore.ApplyDataUpdater;
using Content.ContentWrappers;
using Core;
using Core.Updater;
using Game.Common;
using Network.Connection;

namespace Game.Global.Chat
{
	public class GlobalChatsUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly IRoomConnection _regionUserRoom;

		private readonly NotInstantiateLoadedContent<GlobalScreenContent> _globalScreenLoadedContent;

		private readonly ReceivedRequestsModel _receivedRequestsModel;

		private IRegisterDisposable _disposable;

		private IUpdater _updater;

		private bool _isGlobalContentLoaded;

		public GlobalChatsUpdater(GlobalModel globalModel, IRoomConnection regionUserRoom, NotInstantiateLoadedContent<GlobalScreenContent> globalScreenLoadedContent, ReceivedRequestsModel receivedRequestsModel)
		{
		}

		public void Update()
		{
		}
	}
}
