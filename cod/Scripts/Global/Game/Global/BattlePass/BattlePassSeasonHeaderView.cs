using System;
using Kefir.InspectorAttributes;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using Utils.UiState;

namespace Game.Global.BattlePass
{
	public class BattlePassSeasonHeaderView : MonoBehaviour
	{
		public enum TimerState
		{
			Normal = 0,
			ExpiringSoon = 1
		}

		[field: SerializeField]
		[field: TooltipIcon("Время до конца сезона", null)]
		public TextLabel<TimeSpan> Timer { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Цвет таймера: красный, когда до конца сезона осталось меньше порога ExpiringSoonThresholdMs из BattlePassViewDescriptions", null)]
		public EnumStateElement<TimerState> TimerStateValue { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Заголовок сезона из справочника BattlePassViewDescriptions", null)]
		public TextLabel<LocalizedString> Title { get; private set; }
	}
}
