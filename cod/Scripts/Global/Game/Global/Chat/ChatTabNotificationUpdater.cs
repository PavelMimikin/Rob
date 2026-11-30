using System;
using System.Collections.Generic;
using Core.Updater;
using Framework.Core.Unit;
using UI;

namespace Game.Global.Chat
{
	public class ChatTabNotificationUpdater : IUpdater
	{
		private readonly ChatsModel _chatsModel;

		private readonly List<ValueTuple<TabView<Unit>, ChatTab, IText>> _tabs;

		public ChatTabNotificationUpdater(ChatsModel chatsModel, List<ValueTuple<TabView<Unit>, ChatTab, IText>> tabs)
		{
		}

		public void Update()
		{
		}
	}
}
