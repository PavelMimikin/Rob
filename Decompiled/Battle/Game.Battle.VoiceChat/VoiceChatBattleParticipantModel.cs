using System;
using Epic.OnlineServices;
using Game.Global.VoiceChat;
using Models.References;

namespace Game.Battle.VoiceChat;

public class VoiceChatBattleParticipantModel : VoiceChatRoomParticipantModel
{
	public BattleCharacterSlotDescription SlotDescription { get; set; }

	public Nullable Position { get; set; }

	public Nullable SoundEmitterPosition { get; set; }

	public float PositionCacheEndTime { get; set; }

	public int HideObjectEntityId { get; set; }

	public bool IsPostingAudio { get; set; }

	public VoiceChatBattleParticipantModel(ProductUserId productUserId)
		: base(null)
	{
	}
}
