using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.MainMenu.FutureUpdates
{
	public class FutureUpdatesDialogView : MonoBehaviour
	{
		[SerializeField]
		private ScrollRect _scroll;

		[SerializeField]
		private HorizontalLayoutGroup _layout;

		[field: SerializeField]
		public CompositeButtonView LeftButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView RightButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView CloseButton { get; private set; }

		public RectTransform Container
		{
			get
			{
				return null;
			}
		}

		public float ScrollableWidth
		{
			get
			{
				return 0f;
			}
		}

		public float PanelStep { get; private set; }

		public float ScrollOffset
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public void SetPanelWidth(float width)
		{
		}
	}
}
