using Game.Global.Clan.ClanSettings;
using Game.Global.UI;
using TMPro;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.Clan.ClanSearch
{
	public class ClanSearchDialogView : MonoBehaviour
	{
		private enum ClanCardInfoResultType
		{
			HasResult = 0,
			NoResult = 1
		}

		public enum ActionState
		{
			Join = 0,
			SendRequest = 1,
			RequestSent = 2,
			Locked = 3,
			SearchingInProgress = 4,
			Error = 5,
			NoResult = 6
		}

		[SerializeField]
		private StateElementBase _activeParametersFilters;

		[SerializeField]
		private GameObject _listEmptyContainer;

		[SerializeField]
		private EnumStateElement<ClanCardInfoResultType> _clanCardInfoResultState;

		[Header("ActionsPanel")]
		[SerializeField]
		private StateGroup _actionState;

		[SerializeField]
		private TextMeshProUGUI _description;

		[field: Header("Main")]
		[field: SerializeField]
		public CompositeButtonView Close { get; private set; }

		[field: Header("Filters")]
		[field: SerializeField]
		public InputFieldWithErrorView Name { get; private set; }

		[field: SerializeField]
		public CompositeButtonView NameFilterSearch { get; private set; }

		[field: SerializeField]
		public LoadingView NameFilterSearchLoading { get; private set; }

		[field: SerializeField]
		public ToggleStateView ToggleView { get; private set; }

		[field: SerializeField]
		public DropdownView LanguageFilter { get; private set; }

		[field: Header("Content")]
		[field: SerializeField]
		public Transform Content { get; private set; }

		[field: Header("ClanInfo")]
		[field: SerializeField]
		public ClanCardInfoView ClanCard { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Join { get; private set; }

		[field: SerializeField]
		public CompositeButtonView SendRequest { get; private set; }

		public void SetParametersFiltersActive(bool active)
		{
		}

		public void SetDescription(string description)
		{
		}

		public void SetActionState(ActionState value)
		{
		}

		public void SetListEmpty(bool value)
		{
		}

		public void SetClanCardInfoResult(bool hasResult)
		{
		}
	}
}
