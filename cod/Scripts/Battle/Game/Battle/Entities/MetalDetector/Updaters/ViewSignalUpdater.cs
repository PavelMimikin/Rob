using Core;
using Core.Updater;
using Game.Battle.Entities.MetalDetector.Models;
using Game.Battle.Entities.MetalDetector.Views;

namespace Game.Battle.Entities.MetalDetector.Updaters
{
	public class ViewSignalUpdater : IUpdater
	{
		private readonly MetalDetectorEntityView _metalDetectorView;

		private readonly MetalDetectorClientModel _clientModel;

		private bool _isSignal;

		public ViewSignalUpdater(MetalDetectorEntityView metalDetectorView, MetalDetectorClientModel clientModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateViewSignal()
		{
		}
	}
}
