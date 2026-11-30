using Core.Updater;
using Framework.Core.Now;
using Game.Global.ModalDialog;

namespace Game.Battle.DeathDialog
{
	public class DeathDialogStopSoftTimeUpdater : IUpdater
	{
		private readonly DeathScreenModel _model;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly ISetNow _now;

		private long _lastTs;

		public DeathDialogStopSoftTimeUpdater(DeathScreenModel model, ModalDialogModel modalDialogModel, ISetNow now)
		{
		}

		public void Update()
		{
		}

		private void StopSoftTime()
		{
		}
	}
}
