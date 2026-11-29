using Epic.OnlineServices;
using Utils.WwiseTPSO.Runtime.AudioInput;

namespace Game.Global.VoiceChat;

public class VoiceChatRoomParticipantModel
{
	public ProductUserId ProductUserId { get; }

	public string ProductUserIdString { get; }

	public bool IsMuted { get; set; }

	public bool IsSpeaking { get; set; }

	public AudioInputBuffer AudioBuffer { get; }

	public long LastActiveSpeakingTs { get; set; }

	public VoiceChatRoomParticipantModel(ProductUserId productUserId)
	{
	}
}
