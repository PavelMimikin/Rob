using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;

namespace Game.Global
{
	public class RealmAgeViewUpdater : UpdaterPoolItem, IUpdater
	{
		private RealmEntryView _view;

		private RealmEntry _realm;

		private INow _now;

		private SwitchRealmViewDescription _switchRealmViewDescription;

		private GlobalModel _globalModel;

		private UpdaterPool _updaterPool;

		private IRegisterDisposable _disposable;

		private long _lifetimeEndTs;

		private long _oldStartTs;

		private IUpdater _pointerButtonDelayInputUpdater;

		private IUpdater _openTooltipMiniOnTriggerUpdater;

		private bool _isOld;

		private bool _isLifetimeEnded;

		public RealmAgeViewUpdater Init(RealmEntryView view, RealmEntry realm, INow now, SwitchRealmViewDescription switchRealmViewDescription, GlobalModel globalModel, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private static bool IsFull(RealmEntry realm)
		{
			return false;
		}

		private void CreateOldRealmTooltipUpdaters()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
