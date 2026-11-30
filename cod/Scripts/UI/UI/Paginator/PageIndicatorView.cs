using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace UI.Paginator
{
	public class PageIndicatorView : MonoBehaviour
	{
		public enum PageIndicatorState
		{
			Inactive = 0,
			Selected = 1,
			Edge = 2
		}

		[SerializeField]
		private StateGroup indicatorStateGroup;

		[SerializeField]
		private Image _image;

		[field: SerializeField]
		public ClickButtonView ButtonView { get; private set; }

		[field: SerializeField]
		public int Index { get; private set; }

		public float Alpha
		{
			get
			{
				return 0f;
			}
		}

		public void SetState(PageIndicatorState state)
		{
		}

		public void SetAlpha(float alpha)
		{
		}

		public void SetActive(bool isActive)
		{
		}

		public void SetIndex(int index)
		{
		}

		private void OnValidate()
		{
		}
	}
}
