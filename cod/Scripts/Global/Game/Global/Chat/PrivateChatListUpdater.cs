using System.Collections.Generic;
using Core.Updater;
using Models.Data.Chat;
using Network.Connection;

namespace Game.Global.Chat
{
	public class PrivateChatListUpdater : IUpdater
	{
		private readonly PrivateChatUsersData _usersData;

		private readonly BlacklistData _blacklistData;

		private readonly PrivateChatChannelsModel _chatChannels;

		private readonly List<long> _toRemove;

		private readonly PrivateChatContext _privateChatContext;

		private readonly ChatAccessRules _accessRules;

		public PrivateChatListUpdater(PrivateChatUsersData usersData, BlacklistData blacklistData, GlobalModel globalModel, IRoomConnection userRoom)
		{
		}

		public void Update()
		{
		}
	}
}
