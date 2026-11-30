using Core.Updater;
using Framework.Core.Now;
using Inputs;
using UI;
using UI.InputValidators;

namespace Game.Global.Chat
{
	public class ChatInputViewUpdater : IUpdater
	{
		private readonly ChatDialogView _chatDialogView;

		private readonly WhitespacesTrimInputValidator _inputValidator;

		private readonly ChatDialogModel _dialogModel;

		private readonly INow _now;

		private readonly ChatLocalization _chatLocalization;

		private readonly Text<long> _cooldownWarning;

		private readonly Text<long> _restrictedWarning;

		private readonly PrivateChatChannelsModel _privateChatChannels;

		private readonly GlobalModel _globalModel;

		private readonly InputHandlersManager _inputHandlers;

		private string _lastNickName;

		private ChatDialogView.ChatInputState _chatInputState;

		public ChatInputViewUpdater(ChatDialogView chatDialogView, WhitespacesTrimInputValidator inputValidator, GlobalModel globalModel, ChatDialogModel dialogModel, ChatViewDescription chatViewDescription, INow now, InputHandlersManager inputHandlers)
		{
		}

		public void Update()
		{
		}

		private IText GetWarning(ChatInputModel.NoInput noInput)
		{
			return null;
		}

		private IText GetCooldownWarning(long cooldownEndTs)
		{
			return null;
		}
	}
}
