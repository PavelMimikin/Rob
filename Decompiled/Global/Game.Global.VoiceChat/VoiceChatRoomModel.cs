using Epic.OnlineServices;

namespace Game.Global.VoiceChat;

public abstract class VoiceChatRoomModel
{
	public readonly VoiceChatRoomNotificationsModel NotificationsModel;

	public readonly VoiceChatRoomCredentialsModel Credentials;

	public readonly VoiceChatRoomConnectionModel ConnectionModel;

	public readonly VoiceChatParticipantsModel ParticipantsModel;

	public string RoomName { get; }

	public bool HasSpeakingInput { get; set; }

	protected VoiceChatRoomModel(string roomName)
	{
	}

	public abstract VoiceChatRoomParticipantModel CreateParticipantModel(ProductUserId productUserId);
}
