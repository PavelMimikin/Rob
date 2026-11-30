using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Battle.Use
{
	public class UseHintView : MonoBehaviour
	{
		private const int _enable = 1;

		private const int _disable = 0;

		private bool? _hasIcon;

		[SerializeField]
		private StateGroup _hintStatusStateGroup;

		[SerializeField]
		private StateGroup _selectedStateGroup;

		[SerializeField]
		private StateElementBase _viabilityStateGroup;

		[SerializeField]
		private LocalizeStringEvent _actionName;

		[SerializeField]
		private TMP_Text _iconTip;

		private string _icon;

		public void SetHintName(LocalizedString action, string pictogram)
		{
		}

		public void SetHintStatus(bool active)
		{
		}

		public void SetSelectedState(bool isEnabled)
		{
		}

		public void SetVisible(bool isVisible)
		{
		}
	}
}
