using Core.Pool;
using Core.Updater;

namespace Game.Global.ModalDialog.TransferCoin
{
	public class ModalTransferCoinUpdater : UpdaterPoolItem, IUpdater
	{
		private ModalTransferCoinModel _model;

		private ModalTransferCoinView _view;

		public ModalTransferCoinUpdater Init(ModalTransferCoinModel model, ModalTransferCoinView view)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private bool IsInputStarted(int value, bool isFocused)
		{
			return false;
		}

		void IUpdater.Update()
		{
		}
	}
}
