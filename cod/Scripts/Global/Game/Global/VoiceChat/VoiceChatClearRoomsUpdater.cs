using System.Collections.Generic;
using Core.Updater;

namespace Game.Global.VoiceChat
{
	public class VoiceChatClearRoomsUpdater : IUpdater
	{
		private readonly VoiceChatGlobalModel _voiceChatGlobalModel;

		private readonly HashSet<VoiceChatRoomModel> _roomsToClear;

		public VoiceChatClearRoomsUpdater(VoiceChatGlobalModel voiceChatGlobalModel)
		{
		}

		public void Update()
		{
		}

		private void ClearRoomsToAdd()
		{
		}

		private void ClearRoomsToRemove()
		{
		}
	}
}
