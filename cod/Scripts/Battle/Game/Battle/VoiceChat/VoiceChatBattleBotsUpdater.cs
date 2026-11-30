using System.Collections.Generic;
using Core.Updater;
using Models.Models.BattleCharacterSlots;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattleBotsUpdater : IUpdater
	{
		private const int _sampleRate = 48000;

		private const int _maxSamplesPerFrame = 4096;

		private const float _amplitude = 0.3f;

		private readonly BattleCharacterSlotsModel _battleCharacterSlotsModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel;

		private readonly Dictionary<string, VoiceChatBattleBotModel> _bots;

		private readonly List<string> _idsToRemove;

		private readonly short[] _samples;

		private float _samplesRemainder;

		public VoiceChatBattleBotsUpdater(BattleModel battleModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateParticipants()
		{
		}

		private bool IsDead(BattleCharacterSlotModel slotModel)
		{
			return false;
		}

		private void WriteAudio()
		{
		}
	}
}
