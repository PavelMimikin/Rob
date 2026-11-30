using System.Runtime.CompilerServices;
using Game.Shared.Models.Screens;

namespace Game.Global.Chat
{
	public class ChatDialogModel : ScreenModel
	{
		private readonly ChatsModel _chatsModel;

		public bool IsInputFieldFocused;

		public ChatTab SelectedTab;

		[CompilerGenerated]
		private readonly ChatContextModel _003CContext_003Ek__BackingField;

		public ChatContextModel Context
		{
			[CompilerGenerated]
			get
			{
				return _003CContext_003Ek__BackingField;
			}
		}

		public ChatChannelModel SelectedChannel
		{
			get
			{
				return null;
			}
		}

		public ChatDialogModel(ChatsModel chatsModel)
		{
		}

		public void Open()
		{
		}

		public void OpenPrivate(long publicId)
		{
		}

		public void Close()
		{
		}
	}
}
