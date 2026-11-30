using Core.Pool;
using Core.Updater;
using Game.Global;

namespace Game.MainMenu
{
	public class RealmInfoSelectedViewUpdater : UpdaterPoolItem, IUpdater
	{
		private RealmEntryView _view;

		private RealmsInfoModel _realmsInfo;

		private RealmEntry _realm;

		public RealmInfoSelectedViewUpdater Init(RealmEntryView view, RealmsInfoModel realmsInfo, RealmEntry realm)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
