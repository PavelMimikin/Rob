using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global.ModalDialog.Views
{
	public class TextFieldSearchView : MonoBehaviour
	{
		public enum SearchResult
		{
			Default = 0,
			Active = 1,
			Error = 3
		}

		[SerializeField]
		private StateGroup _state;

		[SerializeField]
		private LocalizeStringEvent _searchResult;

		private string _oldText;

		private LocalizedString _oldError;

		private LocalizedString _oldLocalizedString;

		[field: SerializeField]
		public TMP_InputField TextField { get; private set; }

		public void SetState(SearchResult searchResult)
		{
		}

		public void SetResultText(LocalizedString localizedString)
		{
		}
	}
}
