using Content;
using Core;
using Core.Updater;
using Game.Global.UserColor;
using Game.UI;

namespace Game.Global.Chat
{
	public class PrivateChatTabViewUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly PrivateChatChannelsModel _privateChat;

		private readonly IUpdater _contactsViewUpdater;

		private readonly ChatDialogView _view;

		private readonly IComponentInstantiateContent<ChatMessageView> _messageTemplate;

		private readonly ChatViewDescription _chatViewDescription;

		private readonly UserColorViewDescriptions _userColorViewDescriptions;

		private readonly ClickableItemsModel<ChatMessagePair> _clickableMessages;

		private IRegisterDisposable _disposable;

		private IUpdater _updater;

		private PrivateChannel _wasSelected;

		public PrivateChatTabViewUpdater(GlobalModel globalModel, PrivateChatChannelsModel privateChat, ChatDialogView view, IComponentInstantiateContent<ChatMessageView> messageTemplate, IComponentInstantiateContent<PrivateChatContactView> contactTemplate, ClickableItemsModel<PrivateChannel> privatesClickableItems, ChatViewDescription chatViewDescription, UserColorViewDescriptions userColorViewDescriptions, ClickableItemsModel<ChatMessagePair> clickableMessages, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void ResolveSelectedChannel()
		{
		}
	}
}
