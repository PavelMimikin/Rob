using Core.Pool;
using Core.Updater;

namespace Game.Battle.Inputs.CompositeUpdaters
{
	public class CanOpenObserverDialogInputUpdater : UpdaterPoolItem, IUpdater
	{
		private ObserverRequestModel _observerRequestModel;

		public CanOpenObserverDialogInputUpdater Init(ObserverRequestModel observerRequestModel)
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
