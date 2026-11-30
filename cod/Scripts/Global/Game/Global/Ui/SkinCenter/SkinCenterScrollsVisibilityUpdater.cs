using Core.Updater;
using Game.Global.SkinCenter.UI.Views;
using Game.Global.UI.SliceScroll;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterScrollsVisibilityUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SliceScrollView _simpleScrollView;

		private readonly SkinCenterContainerView _scrollWithStickyHeadersView;

		public SkinCenterScrollsVisibilityUpdater(SkinCenterDialogModel dialogModel, SliceScrollView simpleScrollView, SkinCenterContainerView scrollWithStickyHeadersView)
		{
		}

		public void Update()
		{
		}
	}
}
