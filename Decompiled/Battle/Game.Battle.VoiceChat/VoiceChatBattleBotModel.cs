namespace Game.Battle.VoiceChat;

public class VoiceChatBattleBotModel
{
	public VoiceChatBattleParticipantModel Participant { get; }

	public float Frequency { get; }

	public double Phase { get; set; }

	public VoiceChatBattleBotModel(VoiceChatBattleParticipantModel participant, float frequency)
	{
	}
}
