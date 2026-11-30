using System.Collections.Generic;
using System.Text;
using Core;
using Core.Updater;
using Game.Global.EpicOnlineServices;
using Game.Global.UI;
using Models.Models.BattleCharacterSlots;
using UnityEngine;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattleParticipantsDebugUpdater : IUpdater
	{
		private readonly EosGlobalModel _eosGlobalModel;

		private readonly BattleCharacterSlotsModel _battleCharacterSlotsModel;

		private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel;

		private readonly VoiceChatBattleDebugView _voiceChatBattleDebugView;

		private readonly UiContainersView _uiContainersView;

		private readonly Transform _baseParent;

		private readonly StringBuilder _stringBuilder;

		private readonly Dictionary<int, VoiceChatBattleParticipantDebugModel> _participantDebugModel;

		private bool _isActive;

		public VoiceChatBattleParticipantsDebugUpdater(EosGlobalModel eosGlobalModel, BattleModel battleModel, VoiceChatBattleDebugView voiceChatBattleDebugView, UiContainersView uiContainersView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateAdditionalInfo()
		{
		}

		private void UpdateParticipantsInfo(VoiceChatBattleDebugModel voiceChatBattleDebugModel)
		{
		}

		private void UpdateParticipantDebugInfo(VoiceChatBattleDebugModel voiceChatBattleDebugModel, VoiceChatBattleParticipantDebugModel participantDebugModel, VoiceChatBattleParticipantModel battleParticipantModel, VoiceChatBattleParticipantDebugView participantDebugView, string nickname)
		{
		}
	}
}
