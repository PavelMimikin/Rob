using Game.Global.Clan.ProtectionSchedule;
using Game.Global.UI;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Battle.ClanBattle.ClanProtectingInfo
{
	public class ClanProtectingInfoDialogView : MonoBehaviour
	{
		public enum ConditionState
		{
			Satisfied = 0,
			NotSatisfied = 1
		}

		public enum BetsPhaseState
		{
			Started = 0,
			Cooldown = 1
		}

		public enum ButtonState
		{
			PlacingBet = 0,
			CancelBet = 1,
			Owned = 2
		}

		[SerializeField]
		public EnumStateElement<ButtonState> ButtonsState;

		[field: SerializeField]
		public ClickButtonView BgClose { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Back { get; private set; }

		[field: SerializeField]
		public ClickableButtonWithLoadingView ConquestButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView CancelBetButton { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent BusinessName { get; private set; }

		[field: SerializeField]
		public TextLabel<int, int> TeamsCapacity { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ConditionState> HasClan { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ConditionState> AvailableByRank { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ConditionState> MinBetCondition { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ConditionState> MinMoneyClanCondition { get; private set; }

		[field: SerializeField]
		public TextLabel<string> BenefitsLabel { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI Timer { get; private set; }

		[field: SerializeField]
		public EnumStateElement<BetsPhaseState> TimerState { get; private set; }

		[field: SerializeField]
		public ClanInfoProtectorView ProtectorView { get; private set; }

		[field: SerializeField]
		public TextLabel<string, Money, Money> MoneyClanText { get; private set; }

		[field: SerializeField]
		public ColorStyleViewDescription MoneyClanColorStyle { get; private set; }

		[field: SerializeField]
		public PointerButtonView ScheduleHintButton { get; private set; }

		[field: SerializeField]
		public ProtectionScheduleTooltipView ScheduleTooltipView { get; private set; }
	}
}
