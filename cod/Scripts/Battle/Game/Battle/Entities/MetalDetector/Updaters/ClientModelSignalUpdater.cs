using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.MetalDetector.Models;
using Models.Models.MetalDetector;

namespace Game.Battle.Entities.MetalDetector.Updaters
{
	public class ClientModelSignalUpdater : IUpdater
	{
		private const long _defaultEndTs = 0L;

		private const long _signalOperationTime = 1500L;

		private readonly MetalDetectorModel _serverModel;

		private readonly MetalDetectorClientModel _clientModel;

		private readonly INow _now;

		private bool _isSignaling;

		private long _endTs;

		public ClientModelSignalUpdater(MetalDetectorModel serverModel, MetalDetectorClientModel clientModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
