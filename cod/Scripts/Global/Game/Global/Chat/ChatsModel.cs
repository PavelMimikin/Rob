using System.Collections.Generic;
using Game.Global.Party;
using Game.Global.PlayerPrefsFile;
using Models.Models.PublicId;

namespace Game.Global.Chat
{
	public class ChatsModel
	{
		public readonly List<ChatChannelModel> Channels;

		public readonly ChatChannelModel Global;

		public readonly ChatChannelModel Battle;

		public readonly ChatChannelModel ShooterPolice;

		public readonly ChatChannelModel Party;

		public readonly ChatChannelModel Clan;

		public readonly PrivateChatChannelsModel PrivateChannels;

		public ChatNotificationPreference ChatNotificationPreference { get; set; }

		public SystemChatPreference SystemChatFilterPreference { get; set; }

		public bool ShowMiniChat { get; set; }

		public bool EnableBadWordFilter { get; set; }

		public bool ShouldShowInitialMessagesInGlobalChat { get; set; }

		public ChatsModel(PublicIdModel publicIdModel, PartyModel partyModel, PlayerPrefsModel playerPrefsModel, ChatSpamRules spamRules)
		{
		}

		private ChatChannelModel Add(ChatChannelModel model)
		{
			return null;
		}
	}
}
