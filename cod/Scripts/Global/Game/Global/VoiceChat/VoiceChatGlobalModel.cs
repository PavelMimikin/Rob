using System.Collections.Generic;

namespace Game.Global.VoiceChat
{
	public class VoiceChatGlobalModel
	{
		public readonly HashSet<VoiceChatRoomModel> ActiveRooms;

		public readonly HashSet<VoiceChatRoomModel> RoomsToAdd;

		public readonly HashSet<VoiceChatRoomModel> RoomsToRemove;

		public void Add(VoiceChatRoomModel roomModel)
		{
		}

		public void Remove(VoiceChatRoomModel roomModel)
		{
		}
	}
}
