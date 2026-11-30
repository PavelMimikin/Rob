using Core.Updater;
using Framework.Core.Now;
using Game.Shared.Models;
using Models.Models.PublicId;

namespace Game.Global.Chat
{
	public class ChatNewMessageSoundUpdater : IUpdater
	{
		private const long _cooldown = 0L;

		private readonly ChatsModel _chatsModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly ChatDialogModel _chatDialog;

		private readonly PublicIdModel _publicIdModel;

		private readonly INow _now;

		private long _cooldownEndTs;

		public ChatNewMessageSoundUpdater(GlobalModel globalModel, ChatDialogModel chatDialog)
		{
		}

		public void Update()
		{
		}

		private void CheckForNewMessageSound(ChatChannelModel channel, long publicId, long now)
		{
		}

		private void PlaySound(long now)
		{
		}
	}
}
