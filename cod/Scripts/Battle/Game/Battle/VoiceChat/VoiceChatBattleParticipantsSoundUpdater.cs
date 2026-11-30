using System.Collections.Generic;
using Content.ContentWrappers;
using Content.Disposable;
using Core;
using Core.Updater;
using Epic.OnlineServices;
using Framework.Core.Now;
using Game.Common;
using Game.Global.SoundEmit;
using Game.Global.VoiceChat;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattleParticipantsSoundUpdater : IUpdater
	{
		private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel;

		private readonly INow _now;

		private readonly VoiceChatViewDescription _voiceChatViewDescription;

		private readonly PooledLoadedComponentContent<SoundEmitterView> _soundEmitterViewContent;

		private readonly Dictionary<ProductUserId, IDisposableContent<SoundEmitterView>> _participantSoundEmittersContent;

		private readonly HashSet<ProductUserId> _participantsToRemove;

		public VoiceChatBattleParticipantsSoundUpdater(BattleModel battleModel, INow now, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateParticipants()
		{
		}

		private void UpdateStates(VoiceChatBattleParticipantModel battleParticipantModel, bool shouldPosting)
		{
		}

		private void UpdateEmitter(VoiceChatBattleParticipantModel battleParticipantModel, bool shouldPosting, out bool hasSoundEmitter, out SoundEmitterView soundEmitterView)
		{
			hasSoundEmitter = default(bool);
			soundEmitterView = null;
		}

		private void UpdateAudioInput(VoiceChatBattleParticipantModel battleParticipantModel, bool shouldPosting, SoundEmitterView soundEmitterView)
		{
		}

		private void ClearParticipants()
		{
		}
	}
}
