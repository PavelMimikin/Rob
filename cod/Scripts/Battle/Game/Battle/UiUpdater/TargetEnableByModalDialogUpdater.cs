using Core;
using Core.Updater;
using Game.Global.ModalDialog;
using Game.Targets;

namespace Game.Battle.UiUpdater
{
	public class TargetEnableByModalDialogUpdater : IUpdater
	{
		private readonly ModalDialogModel _modalDialogModel;

		private readonly TargetModel _targetModel;

		private bool _isOpened;

		public TargetEnableByModalDialogUpdater(ModalDialogModel modalDialogModel, TargetModel targetModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
