using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global.UserColor;
using UI.InfiniteScroll;

namespace Game.Global.Chat
{
	public class MiniChatMessageListUpdater : IUpdater
	{
		private readonly ChatDialogModel _chatDialog;

		private readonly MiniChatView _view;

		private readonly IComponentInstantiateContent<ChatMessageView> _template;

		private readonly ChatViewDescription _chatViewDescription;

		private ChatChannelModel _wasSelected;

		private readonly List<ChatMessageModel> _container;

		private readonly SlidingList<IDisposableContent<ChatMessageView>> _drawnMessages;

		private readonly ChatMessageBuildRules _chatMessageBuildRules;

		private readonly int _capacity;

		private bool _wasVisible;

		public MiniChatMessageListUpdater(GlobalModel globalModel, ChatDialogModel chatDialog, MiniChatView view, IComponentInstantiateContent<ChatMessageView> template, ChatViewDescription chatViewDescription, UserColorViewDescriptions userColorViewDescriptions, IRegisterDisposable disposable)
		{
		}

		private void Clear()
		{
		}

		private IDisposableContent<ChatMessageView> PrintMessage(ChatMessageModel message)
		{
			return null;
		}

		public void Update()
		{
		}

		private void Relocate()
		{
		}

		private void SetupNew()
		{
		}
	}
}
