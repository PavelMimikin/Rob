namespace Game.Global.VoiceChat
{
	public class VoiceChatRoomConnectionModel
	{
		public bool IsConnected { get; set; }

		public bool NeedReconnect { get; set; }

		public bool IsRequesting { get; set; }

		public float CooldownEndTime { get; set; }

		public bool CanJoin()
		{
			return false;
		}

		public bool CanLeave()
		{
			return false;
		}

		public bool CanDispose()
		{
			return false;
		}

		private bool CanRequest()
		{
			return false;
		}
	}
}
