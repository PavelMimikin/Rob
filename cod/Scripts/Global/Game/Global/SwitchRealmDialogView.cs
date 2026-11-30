using Game.Global.Clan.ClanSettings;
using Game.Global.ScheduleTooltip;
using Game.Global.UI;
using Game.Global.UI.SliceScroll;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global
{
	public class SwitchRealmDialogView : MonoBehaviour
	{
		public enum RealmListState
		{
			EmptySearchResult = 0,
			HasResults = 1,
			Loading = 2,
			NoServersAvailable = 3
		}

		[field: SerializeField]
		public InputFieldWithErrorView SearchInput { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI SearchInputRegionPrefix { get; private set; }

		[field: SerializeField]
		public CompositeButtonView SearchConfirmationButton { get; private set; }

		[field: SerializeField]
		public StateElementBase SearchConfirmationButtonState { get; private set; }

		[field: SerializeField]
		public CompositeButtonView RefreshButton { get; private set; }

		[field: SerializeField]
		public LoadingView RefreshLoadingView { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent RegionLabel { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI PingLabel { get; private set; }

		[field: SerializeField]
		public CompositeButtonView RegionTooltipButton { get; private set; }

		[field: SerializeField]
		public RectTransform RegionTooltipContainer { get; private set; }

		[field: SerializeField]
		public SliceScrollView RealmsScrollView { get; private set; }

		[field: SerializeField]
		[field: EnumInfo(typeof(RealmListState))]
		public EnumStateElement<RealmListState> RealmListStateElement { get; private set; }

		[field: SerializeField]
		public CompositeButtonView ConfirmButton { get; private set; }

		[field: SerializeField]
		public EnumStateElement<LoadingStateElement> ConfirmButtonLoadingState { get; private set; }

		[field: SerializeField]
		public GameObject OvercrowdedRealmWarning { get; private set; }

		[field: SerializeField]
		public PointerButtonView ScheduleHintButton { get; private set; }

		[field: SerializeField]
		public RealmScheduleTooltipView ScheduleTooltipView { get; private set; }

		[field: Header("Friends")]
		[field: SerializeField]
		public SwitchRealmFriendsTooltipView FriendsTooltipView { get; private set; }

		[field: SerializeField]
		public ToggleStateView FriendsFilterToggle { get; private set; }

		[field: SerializeField]
		public StateGroup FriendsStateGroup { get; private set; }
	}
}
