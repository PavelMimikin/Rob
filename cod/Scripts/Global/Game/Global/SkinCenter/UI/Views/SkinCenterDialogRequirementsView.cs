using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global.SkinCenter.UI.Views
{
	public class SkinCenterDialogRequirementsView : MonoBehaviour
	{
		[field: SerializeField]
		private StateElementBase ShowState { get; set; }

		[field: SerializeField]
		private LocalizeStringEvent SlicedScrollRequirementLocalize { get; set; }

		[field: SerializeField]
		private LocalizeStringEvent ScrollWithStickyHeadersRequirementLocalize { get; set; }

		[field: SerializeField]
		private Animation[] Animations { get; set; }

		public void Show(LocalizedString requirement)
		{
		}

		public void Glow()
		{
		}

		public void Hide()
		{
		}
	}
}
