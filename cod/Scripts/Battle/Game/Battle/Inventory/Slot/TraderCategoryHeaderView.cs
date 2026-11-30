using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Battle.Inventory.Slot
{
	public class TraderCategoryHeaderView : MonoBehaviour
	{
		[SerializeField]
		private StateGroup _lockedState;

		[SerializeField]
		private LocalizeStringEvent _text;

		private RectTransform _rectTransform;

		[field: SerializeField]
		public CompositeButtonView ButtonView { get; private set; }

		public RectTransform GetRectTransform
		{
			get
			{
				return null;
			}
		}

		public void Activate(LocalizedString title, bool isLocked)
		{
		}
	}
}
