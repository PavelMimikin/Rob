using Game.Shared.Models.Screens;

namespace Game.Global.Chat;

public class ChatDialogModel : ScreenModel
{
	private readonly ChatsModel _chatsModel;

	public bool IsInputFieldFocused;

	public ChatTab SelectedTab;

	public ChatContextModel Context { get; }

	public ChatChannelModel SelectedChannel => null;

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
