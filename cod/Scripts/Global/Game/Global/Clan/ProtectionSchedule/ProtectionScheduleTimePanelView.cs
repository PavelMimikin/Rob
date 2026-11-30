using System;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.Clan.ProtectionSchedule
{
	public class ProtectionScheduleTimePanelView : MonoBehaviour
	{
		public enum PhaseState
		{
			Upcoming = 0,
			Passed = 1
		}

		[field: SerializeField]
		[field: EnumInfo(typeof(PhaseState))]
		public EnumStateElement<PhaseState> BetsPhaseState { get; private set; }

		[field: SerializeField]
		public TextLabel<TimeSpan, TimeSpan> BetsPhaseTimeLabel { get; private set; }

		[field: SerializeField]
		[field: EnumInfo(typeof(PhaseState))]
		public EnumStateElement<PhaseState> ConflictPhaseState { get; private set; }

		[field: SerializeField]
		public TextLabel<TimeSpan, TimeSpan> ConflictPhaseTimeLabel { get; private set; }
	}
}
