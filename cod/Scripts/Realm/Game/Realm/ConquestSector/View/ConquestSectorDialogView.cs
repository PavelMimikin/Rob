using Game.Global.Clan.ProtectionSchedule;
using Game.Global.UI;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Realm.ConquestSector.View
{
	public class ConquestSectorDialogView : MonoBehaviour
	{
		public enum ButtonState
		{
			PlacingBet = 0,
			CancelBet = 1,
			Owned = 2
		}

		[SerializeField]
		public EnumStateElement<ButtonState> ButtonsState;

		[field: SerializeField]
		public CompositeButtonView Close { get; private set; }

		[field: SerializeField]
		public ClickButtonView BgClose { get; private set; }

		[field: SerializeField]
		public ClickableButtonWithLoadingView ConquestButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView CancelBetButton { get; private set; }

		[field: SerializeField]
		public TextLabel<LocalizedString> SectorName { get; private set; }

		[field: SerializeField]
		public TextLabel<global::UI.Money> MinBetText { get; private set; }

		[field: SerializeField]
		public TextLabel<string> LaunderingBenefitText { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent TaxBenefitEvent { get; private set; }

		[field: SerializeField]
		public TextLabel<int, int> TeamSizeText { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ConquestSectorConditionState> HasClan { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ConquestSectorConditionState> AvailableByRank { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ConquestSectorConditionState> HasConquestNeighbor { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ConquestSectorConditionState> MinBetCondition { get; private set; }

		[field: SerializeField]
		public GameObject ConquestNeighborConditionContainer { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI Timer { get; private set; }

		[field: SerializeField]
		public ClanInfoProtectorView ProtectorView { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ConquestSectorBetsPhaseState> TimerState { get; private set; }

		[field: SerializeField]
		public PointerButtonView ScheduleHintButton { get; private set; }

		[field: SerializeField]
		public ProtectionScheduleTooltipView ScheduleTooltipView { get; private set; }
	}
}
