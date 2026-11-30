using Core.Updater;
using Game.Global.PlayerPrefsFile;
using Game.Global.UI;

namespace Game.Battle.VendorTree
{
	public class VendorTreeHintIndicatorUpdater : IUpdater
	{
		private readonly PlayerPrefsModel _playerPrefsModel;

		private readonly NewContentIndicatorView _indicatorView;

		private bool? _isIndicatorActive;

		public VendorTreeHintIndicatorUpdater(PlayerPrefsModel playerPrefsModel, NewContentIndicatorView indicatorView)
		{
		}

		public void Update()
		{
		}
	}
}
