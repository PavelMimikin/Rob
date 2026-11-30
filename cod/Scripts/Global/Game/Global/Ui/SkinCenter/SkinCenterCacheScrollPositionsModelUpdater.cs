using Core.Updater;
using UnityEngine.UI;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterCacheScrollPositionsModelUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly ScrollRect _scrollViewWithStickyHeaders;

		private readonly ScrollRect _slicedScrollView;

		private SkinCenterTab _lastTab;

		public SkinCenterCacheScrollPositionsModelUpdater(SkinCenterDialogModel dialogModel, ScrollRect scrollViewWithStickyHeaders, ScrollRect slicedScrollView)
		{
		}

		public void Update()
		{
		}
	}
}
