using System.Collections.Generic;
using DevToDev.Core.External.Modules.ABTests;
using DevToDev.Core.Internal.Backends.Json.ABTests;
using DevToDev.Core.Internal.Domain.Entities.ABTests;
using DevToDev.Core.Internal.Domain.Models.ABTests;

namespace DevToDev.Core.Internal.Services.ABTests
{
	internal interface IRemoteConfigService
	{
		void PrepareInitialState();

		long? GetABTestsProjectVersion();

		void ResetParametersVersion();

		bool HasNotAppliedRemoteParameters();

		void ClearUpdatedKeys();

		void ClearVersion();

		void SetResetConfigState(bool flag);

		bool GetResetConfigState();

		long? GetLastSavedRemoteVersion();

		void DeleteActiveConfig();

		void SaveUpdatedKeys(IDictionary<string, ERemoteConfigSource> keys);

		ABTestsUserPropertiesEntity GetUserProperties();

		void ApplyABTestConfig(RemoteConfigJson remoteConfig);

		void ApplyExperiments(ABTestsExperimentJson[] remoteExperiments);

		void CreateExperimentState();

		void DeleteExpiredExperiments();

		void MarkAsRefused(params long[] experimentIds);

		void DeleteInactiveExperimentsState(params long[] userId);

		string[] GetExperimentParameterKeys(long experimentId);

		string[] GetActiveExperimentParameterKeys();

		bool ActiveExperimentIsExpired();

		string[] GetActualRemoteDefaultKeys();

		long? GetRemoteParametersVersion();

		void InvalidateActiveConfig();

		RemoteConfigDiff ApplyNewRemoteParameters(RemoteConfigJson json);

		RemoteConfigDiff UpdateCurrentRemoteParameters(RemoteConfigJson json);
	}
}
