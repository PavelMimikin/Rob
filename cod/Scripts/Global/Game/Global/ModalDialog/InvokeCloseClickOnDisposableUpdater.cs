using Core;
using Core.Updater;

namespace Game.Global.ModalDialog
{
	public class InvokeCloseClickOnDisposableUpdater : IUpdater
	{
		private readonly ModalDialogModel _modalDialogModel;

		private readonly ModalDialogData _modalDialogData;

		private readonly IRegisterDisposable _registerDisposable;

		private bool _closeClickInvoked;

		public InvokeCloseClickOnDisposableUpdater(ModalDialogModel modalDialogModel, ModalDialogData modalDialogData, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
