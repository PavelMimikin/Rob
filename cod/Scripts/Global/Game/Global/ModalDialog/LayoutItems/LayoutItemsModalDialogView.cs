using UI.Layout;
using UnityEngine;

namespace Game.Global.ModalDialog.LayoutItems
{
	public class LayoutItemsModalDialogView : MonoBehaviour
	{
		private RectTransform _layoutRectTransform;

		[field: SerializeField]
		public LayoutGroupElement Layout { get; private set; }

		[field: SerializeField]
		public NumberItemLayoutDialogView NumberItem { get; private set; }

		public RectTransform ItemsContainer
		{
			get
			{
				return null;
			}
		}
	}
}
