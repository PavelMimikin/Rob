using Core.Updater;
using Game.Global;

namespace Game.Realm
{
	public class RealmViewEnableUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly RealmScreenView _realmScreenView;

		private bool _isEnabled;

		public RealmViewEnableUpdater(GlobalModel globalModel, RealmScreenView realmScreenView)
		{
		}

		public void Update()
		{
		}

		private bool IsMainCameraEnabled()
		{
			return false;
		}
	}
}
