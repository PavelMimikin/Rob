using UnityEngine;
using UnityEngine.UI;

namespace Game.Global.SkinCenter.UI.Views
{
	public class ScrollWithStickyHeadersView : SkinCenterContainerView
	{
		private bool _needRebuild;

		[field: SerializeField]
		public ScrollRect Scroll { get; private set; }

		[field: SerializeField]
		public GridWithStickyHeaderView[] GridWithHeaderViews { get; set; }

		private void Rebuild()
		{
		}

		public void SetNeedRebuild()
		{
		}

		private void LateUpdate()
		{
		}
	}
}
