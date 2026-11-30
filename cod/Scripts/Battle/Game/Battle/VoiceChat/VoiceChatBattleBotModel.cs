using System.Runtime.CompilerServices;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattleBotModel
	{
		[CompilerGenerated]
		private readonly VoiceChatBattleParticipantModel _003CParticipant_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CFrequency_003Ek__BackingField;

		public VoiceChatBattleParticipantModel Participant
		{
			[CompilerGenerated]
			get
			{
				return _003CParticipant_003Ek__BackingField;
			}
		}

		public float Frequency
		{
			[CompilerGenerated]
			get
			{
				return _003CFrequency_003Ek__BackingField;
			}
		}

		public double Phase { get; set; }

		public VoiceChatBattleBotModel(VoiceChatBattleParticipantModel participant, float frequency)
		{
		}
	}
}
