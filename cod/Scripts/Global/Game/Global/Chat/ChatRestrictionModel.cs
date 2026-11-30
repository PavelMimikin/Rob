namespace Game.Global.Chat
{
	public class ChatRestrictionModel
	{
		public bool IsTextChatAvailable { get; set; }

		public bool IsVoiceChatAvailable { get; set; }

		public bool HasActiveBuff
		{
			get
			{
				return false;
			}
		}
	}
}
