using Core.Pool;
using Core.Updater;
using Game.Global.ModalDialog;

namespace Game.Global.SettingsDialog
{
	public class ToggleLMBInclusionOnHoveringButtonsDuringRebindingOperationUpdater : UpdaterPoolItem, IUpdater
	{
		private InputActionBinder _inputActionBinder;

		private ModalDialogModel _modalDialogModel;

		private bool _isHovering;

		public ToggleLMBInclusionOnHoveringButtonsDuringRebindingOperationUpdater Init(InputActionBinder inputActionBinder, ModalDialogModel modalDialogModel)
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
