using System;
using System.Collections.Generic;
using Core.Updater;
using Framework.Core.Unit;
using UI;
using Utils.UiState;

namespace Game.Global.Chat
{
	public class ChatSelectedTabViewUpdater : IUpdater
	{
		private readonly ChatDialogModel _chatDialog;

		private readonly EnumStateElement<ChatDialogView.ChatScreen> _stateScreen;

		private readonly List<ValueTuple<TabView<Unit>, ChatTab, IText>> _tabViews;

		private readonly ChatDialogView _view;

		public ChatSelectedTabViewUpdater(ChatDialogModel chatDialog, ChatDialogView view, List<ValueTuple<TabView<Unit>, ChatTab, IText>> tabViews)
		{
		}

		public void Update()
		{
		}
	}
}
