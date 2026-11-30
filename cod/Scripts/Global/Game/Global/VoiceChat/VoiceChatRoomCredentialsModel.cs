namespace Game.Global.VoiceChat
{
	public class VoiceChatRoomCredentialsModel
	{
		public string RoomUrl { get; private set; }

		public string RoomToken { get; private set; }

		public bool IsValid
		{
			get
			{
				return false;
			}
		}

		public void Set(string roomUrl, string roomToken)
		{
		}

		public void Clear()
		{
		}
	}
}
