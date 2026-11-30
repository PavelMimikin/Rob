using Analytics.Providers;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.Analytics.Tpm;
using Game.Shared;
using Game.Shared.Models;
using GameStates;
using Network.Connections;

namespace Game.Global.Analytics
{
	public class PerformanceMonitoringUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly ConnectionState _connectionState;

		private readonly LoadingModel _loadingModel;

		private readonly IFluentAnalyticsBatchProvider _batchAnalyticsProvider;

		private readonly TpmEkProbeRunner _tpmEkProbeRunner;

		private readonly PerformanceMonitoringModel _model;

		private readonly IUpdater[] _updaters;

		private string _uid;

		private TpmEkProbeResult _tpmEkProbeResult;

		public PerformanceMonitoringUpdater(GlobalModel globalModel, ConnectionState connectionState, IRoomConnections roomConnections, INow now, TpmEkProbeRunner tpmEkProbeRunner)
		{
		}

		public void Update()
		{
		}

		private void UpdateTpmEkProbeResult()
		{
		}

		private void UpdateSceneModel()
		{
		}

		private PerformanceMonitoringSceneInfo CreateSceneInfo(ILoadScreen screen)
		{
			return null;
		}

		private void SetSceneInfoLoaded()
		{
		}

		private void SetSceneInfoLeaving()
		{
		}

		private string GetSceneId(ILoadScreen screen)
		{
			return null;
		}
	}
}
