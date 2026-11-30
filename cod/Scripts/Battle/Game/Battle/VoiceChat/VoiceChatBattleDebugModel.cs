namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattleDebugModel
	{
		public bool IsGizmosEnabled { get; set; }

		public ParticipantsStatisticMode ParticipantsStatisticMode { get; set; }

		public bool IsThreadTestEnabled { get; set; }

		public float ThreadTestInterval { get; set; }

		public bool IsSpamEnabled { get; set; }

		public bool IsSpamReceiving { get; set; }

		public bool IsSpamSending { get; set; }

		public float SpamInterval { get; set; }

		public bool IsDeviceIdResetRequested { get; set; }
	}
}
