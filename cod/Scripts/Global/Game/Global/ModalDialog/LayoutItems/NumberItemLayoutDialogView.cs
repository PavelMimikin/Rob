using UI;
using UnityEngine;

namespace Game.Global.ModalDialog.LayoutItems
{
	public class NumberItemLayoutDialogView : MonoBehaviour
	{
		private RectTransform _rectTransform;

		[field: SerializeField]
		public TextLabel<int> Count { get; private set; }

		public RectTransform RectTransform
		{
			get
			{
				return null;
			}
		}
	}
}
