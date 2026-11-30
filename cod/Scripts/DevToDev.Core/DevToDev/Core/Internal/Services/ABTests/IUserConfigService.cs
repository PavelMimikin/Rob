using System.Collections.Generic;
using DevToDev.Core.External.Modules.ABTests;
using DevToDev.Core.Internal.Domain.Entities.ABTests;

namespace DevToDev.Core.Internal.Services.ABTests
{
	internal interface IUserConfigService
	{
		IDictionary<string, object> DefaultParams { get; set; }

		void SetCurrentUserLevel(int? level);

		int GetCurrentUserLevel();

		bool ToRemoteConfigParameters(ABTestsExperimentMarkerEntity marker = null);

		void ResetParametersToLocal();

		void ResetParametersToDefaults();

		IDictionary<string, RemoteConfigValue> GetConfig();

		IDictionary<string, RemoteConfigValue> GetConfigWithoutTestingExperiment();

		IDictionary<string, RemoteConfigValue> GetTestExperimentConfig(ABTestsExperimentMarkerEntity marker);

		IDictionary<string, object> GetUserConfig();

		IDictionary<string, ERemoteConfigSource> GetChangedConfigParams();
	}
}
