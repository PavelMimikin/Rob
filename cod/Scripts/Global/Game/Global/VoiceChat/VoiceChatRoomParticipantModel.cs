using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Utils.WwiseTPSO.Runtime.AudioInput;

namespace Game.Global.VoiceChat
{
	public class VoiceChatRoomParticipantModel
	{
		[CompilerGenerated]
		private readonly ProductUserId _003CProductUserId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CProductUserIdString_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AudioInputBuffer _003CAudioBuffer_003Ek__BackingField;

		public ProductUserId ProductUserId
		{
			[CompilerGenerated]
			get
			{
				return _003CProductUserId_003Ek__BackingField;
			}
		}

		public string ProductUserIdString
		{
			[CompilerGenerated]
			get
			{
				return _003CProductUserIdString_003Ek__BackingField;
			}
		}

		public bool IsMuted { get; set; }

		public bool IsSpeaking { get; set; }

		public AudioInputBuffer AudioBuffer
		{
			[CompilerGenerated]
			get
			{
				return _003CAudioBuffer_003Ek__BackingField;
			}
		}

		public long LastActiveSpeakingTs { get; set; }

		public VoiceChatRoomParticipantModel(ProductUserId productUserId)
		{
		}
	}
}
