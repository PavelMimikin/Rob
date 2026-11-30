using Core.Pool;
using Core.Updater;

namespace Game.Global.ModalDialog.Countdown
{
	public class ModalCountdownUpdater : UpdaterPoolItem, IUpdater
	{
		private ModalCountdownModel _modalCountdownModel;

		private ModalCountdownView _modalCountdownView;

		private long _timeLeft;

		public ModalCountdownUpdater Init(ModalCountdownModel modalCountdownModel, ModalCountdownView modalCountdownView)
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
