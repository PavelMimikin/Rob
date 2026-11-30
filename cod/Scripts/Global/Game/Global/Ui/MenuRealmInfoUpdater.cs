using Core;
using Core.Pool;
using Core.Updater;

namespace Game.Global.UI
{
	public class MenuRealmInfoUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly MenuRealmInfoView _view;

		private readonly CopyRealmIdUpdater _realmIdUpdater;

		public MenuRealmInfoUpdater(GlobalModel globalModel, MenuRealmInfoView view, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
