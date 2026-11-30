using Epic.OnlineServices;
using Game.Global.VoiceChat;
using Models.References;
using UnityEngine;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattleParticipantModel : VoiceChatRoomParticipantModel
	{
		public BattleCharacterSlotDescription SlotDescription { get; set; }

		public Vector3? Position { get; set; }

		public Vector3? SoundEmitterPosition { get; set; }

		public float PositionCacheEndTime { get; set; }

		public int HideObjectEntityId { get; set; }

		public bool IsPostingAudio { get; set; }

		public VoiceChatBattleParticipantModel(ProductUserId productUserId)
			: base(null)
		{
		}
	}
}
