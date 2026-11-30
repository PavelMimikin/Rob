using Core.Pool;
using Core.Updater;
using Game.Global.Inventory.Reveal.Models;
using UI;

namespace Game.Battle.Inventory
{
	public class TouchTakeAllButtonDisableUpdater : UpdaterPoolItem, IUpdater
	{
		private BusySlotsModel _busySlotsModel;

		private IRevealContainerModel _revealContainerModel;

		private CompositeButtonView _takeAllCompositeButton;

		private bool _isEnabled;

		public TouchTakeAllButtonDisableUpdater Init(BusySlotsModel busySlotsModel, IRevealContainerModel revealContainerModel, CompositeButtonView takeAllCompositeButton)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void SetEnabled(bool isEnabled)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
