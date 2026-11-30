using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DevToDev.Core.Internal.Tools;

namespace DevToDev.Core.External.Modules.ABTests
{
	internal interface IABTestsModule
	{
		bool ToInit { get; set; }

		double RemoteConfigWaiting { get; set; }

		double GroupDefinitionWaiting { get; set; }

		bool IsCacheTestExperimentRequested { get; }

		IDictionary<string, object> DefaultParams { get; set; }

		bool IsTestExperimentActive { get; }

		IDictionary<string, object> RemoteParams { get; }

		Action<ERemoteConfigReceiveResult> OnRemoteConfigReceive { get; set; }

		Action<ERemoteConfigChangeResult, Error> OnRemoteConfigChange { get; set; }

		Action OnRemoteConfigPrepare { get; set; }

		Action<IDictionary<string, ERemoteConfigSource>> OnRemoteConfigUpdate { get; set; }

		Action OnRemoteConfigDeleteExperiment { get; set; }

		void CacheTestExperiment();

		IDictionary<string, RemoteConfigValue> GetConfig();

		IDictionary<string, RemoteConfigValue> GetConfigWithoutTestingExperiment();

		IDictionary<string, RemoteConfigValue> GetTestExperimentConfig();

		IDictionary<string, ERemoteConfigSource> GetChangedConfigParams();

		void SetCurrentUserLevel(int? level);

		void ClearUpdatedKeys();

		Task InitModule();

		Task ApplyConfig();

		Task ResetConfig();

		Task ResetActiveConfigData();

		Task InvalidateActiveConfig();
	}
}
