using Content;
using Core;
using Core.Updater;
using Game.Global.UserColor;
using Game.UI;

namespace Game.Global.Chat
{
	public class ChatRebuildMessageListByTabUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly ChatDialogModel _chatDialog;

		private readonly ChatDialogView _view;

		private readonly IComponentInstantiateContent<ChatMessageView> _messageTemplate;

		private readonly IComponentInstantiateContent<PrivateChatContactView> _contactTemplate;

		private readonly ChatViewDescription _chatViewDescription;

		private readonly UserColorViewDescriptions _userColorViewDescriptions;

		private readonly ClickableItemsModel<PrivateChannel> _privatesClickableItems;

		private readonly ClickableItemsModel<ChatMessagePair> _clickableMessages;

		private ChatTab _oldTab;

		private IUpdater _updater;

		private IRegisterDisposable _disposable;

		public ChatRebuildMessageListByTabUpdater(GlobalModel globalModel, ChatDialogModel chatDialog, ChatDialogView view, IComponentInstantiateContent<ChatMessageView> messageTemplate, IComponentInstantiateContent<PrivateChatContactView> contactTemplate, ChatViewDescription chatViewDescription, UserColorViewDescriptions userColorViewDescriptions, ClickableItemsModel<PrivateChannel> privatesClickableItems, ClickableItemsModel<ChatMessagePair> clickableItemsModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void ResolveSelectedTab()
		{
		}
	}
}
