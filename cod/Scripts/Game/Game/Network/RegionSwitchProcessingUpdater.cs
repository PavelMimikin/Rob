using Core.Updater;
using Framework.Core.Now;
using Game.Global.ProcessingDialog;
using Game.Shared;

namespace Game.Network
{
	public class RegionSwitchProcessingUpdater : IUpdater
	{
		private const long _timeout = 60000L;

		private readonly GameModel _gameModel;

		private readonly ProcessingScreenModel _processingScreenModel;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly INow _now;

		private bool _wasStarted;

		private long _startTime;

		public RegionSwitchProcessingUpdater(GameModel gameModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
