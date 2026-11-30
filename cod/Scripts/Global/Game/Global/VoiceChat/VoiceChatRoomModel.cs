using System.Runtime.CompilerServices;
using Epic.OnlineServices;

namespace Game.Global.VoiceChat
{
	public abstract class VoiceChatRoomModel
	{
		[CompilerGenerated]
		private readonly string _003CRoomName_003Ek__BackingField;

		public readonly VoiceChatRoomNotificationsModel NotificationsModel;

		public readonly VoiceChatRoomCredentialsModel Credentials;

		public readonly VoiceChatRoomConnectionModel ConnectionModel;

		public readonly VoiceChatParticipantsModel ParticipantsModel;

		public string RoomName
		{
			[CompilerGenerated]
			get
			{
				return _003CRoomName_003Ek__BackingField;
			}
		}

		public bool HasSpeakingInput { get; set; }

		protected VoiceChatRoomModel(string roomName)
		{
		}

		public abstract VoiceChatRoomParticipantModel CreateParticipantModel(ProductUserId productUserId);
	}
}
