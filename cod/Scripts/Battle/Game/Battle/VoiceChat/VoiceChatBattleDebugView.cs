using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattleDebugView : MonoBehaviour
	{
		[SerializeField]
		private TMP_Text _additionalText;

		[Space]
		[SerializeField]
		private Transform _participantsGroupContainer;

		[SerializeField]
		private VoiceChatBattleParticipantDebugView _participantDebugView;

		private readonly List<VoiceChatBattleParticipantDebugView> _participantDebugViews;

		public void SetAdditionalText(string additionalText)
		{
		}

		public Span<VoiceChatBattleParticipantDebugView> GetViews(int requiredCount)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<VoiceChatBattleParticipantDebugView>);
		}

		private void OnValidate()
		{
		}
	}
}
