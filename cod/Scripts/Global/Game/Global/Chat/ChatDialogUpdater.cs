using System;
using System.Collections.Generic;
using Core;
using Core.Updater;
using Framework.Core.Unit;
using Game.Common;
using Game.UI;
using Inputs;
using Network.Connections;
using UI;
using UnityEngine;

namespace Game.Global.Chat
{
	public class ChatDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public ChatDialogUpdater(GlobalModel globalModel, ChatDialogModel chatDialogModel, GlobalScreenContent globalScreenContent, InputHandlersManager inputHandlers, InputActions inputActions, RectTransform parent, IRoomConnections roomConnections, IRegisterDisposable disposable)
		{
		}

		private void RegisterTab(ChatTab tab, TabView<Unit> tabView, ClickableItemsModel<ChatTab> chatTabs, List<ValueTuple<TabView<Unit>, ChatTab, IText>> tabViews, IText chatTitle)
		{
		}

		public void Update()
		{
		}
	}
}
