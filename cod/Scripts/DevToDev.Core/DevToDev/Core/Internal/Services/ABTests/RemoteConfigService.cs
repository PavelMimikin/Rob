using System.Collections.Generic;
using DevToDev.Core.External.Modules.ABTests;
using DevToDev.Core.Internal.Backends.Json.ABTests;
using DevToDev.Core.Internal.Domain.Entities.ABTests;
using DevToDev.Core.Internal.Domain.Models.ABTests;
using DevToDev.Core.Internal.Managers;
using DevToDev.Core.Internal.Storages;
using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Services.ABTests
{
	internal class RemoteConfigService : IRemoteConfigService
	{
		private readonly IStateManager stateManager;

		private readonly IABTestsManager abTestsManager;

		private readonly IRepository<ABTestsProjectEntity> abTestsProjectRepository;

		private readonly IRepository<RemoteConfigParameters> remoteConfigParametersRepository;

		private readonly IRepository<ABTestsExperimentEntity> abTestsExperimentRepository;

		private readonly IRepository<ABTestsExperimentStateEntity> abTestsExperimentStateRepository;

		public RemoteConfigService(IStateManager stateManager, IABTestsManager abTestsManager, IRepository<ABTestsProjectEntity> abTestsProjectRepository, IRepository<ABTestsExperimentEntity> abTestsExperimentRepository, IRepository<RemoteConfigParameters> remoteConfigParametersRepository, IRepository<ABTestsExperimentStateEntity> abTestsExperimentStateRepository)
		{
		}

		public bool HasNotAppliedRemoteParameters()
		{
			return false;
		}

		public void ResetParametersVersion()
		{
		}

		public void ClearUpdatedKeys()
		{
		}

		public void ClearVersion()
		{
		}

		public void SetResetConfigState(bool flag)
		{
		}

		public bool GetResetConfigState()
		{
			return false;
		}

		public long? GetLastSavedRemoteVersion()
		{
			return null;
		}

		public void DeleteActiveConfig()
		{
		}

		public void SaveUpdatedKeys(IDictionary<string, ERemoteConfigSource> keys)
		{
		}

		public void ApplyExperiments(ABTestsExperimentJson[] remoteExperiments)
		{
		}

		public void ApplyABTestConfig(RemoteConfigJson remoteConfig)
		{
		}

		public void CreateExperimentState()
		{
		}

		public void DeleteExpiredExperiments()
		{
		}

		public void DeleteInactiveExperimentsState(params long[] userIds)
		{
		}

		public string[] GetExperimentParameterKeys(long experimentId)
		{
			return null;
		}

		public string[] GetActiveExperimentParameterKeys()
		{
			return null;
		}

		public bool ActiveExperimentIsExpired()
		{
			return false;
		}

		public string[] GetActualRemoteDefaultKeys()
		{
			return null;
		}

		public long? GetRemoteParametersVersion()
		{
			return null;
		}

		public void InvalidateActiveConfig()
		{
		}

		public RemoteConfigDiff ApplyNewRemoteParameters(RemoteConfigJson json)
		{
			return null;
		}

		public RemoteConfigDiff UpdateCurrentRemoteParameters(RemoteConfigJson json)
		{
			return null;
		}

		private RemoteConfigParameters GetRemoteParameters()
		{
			return null;
		}

		private ABTestsExperimentMarkerEntity GetActiveExperimentMarker()
		{
			return null;
		}

		private static void EnrichDiff(string key, object value, RemoteConfigDiff diff)
		{
		}

		private static bool AreDictionariesEqual(IDictionary<string, object> left, IDictionary<string, object> right)
		{
			return false;
		}

		private static bool AreValuesEqual(object left, object right)
		{
			return false;
		}

		private static bool IsEmptyArrayValue(object value)
		{
			return false;
		}

		private static JToken ToToken(object value)
		{
			return null;
		}

		public long? GetABTestsProjectVersion()
		{
			return null;
		}

		public ABTestsUserPropertiesEntity GetUserProperties()
		{
			return null;
		}

		public void MarkAsRefused(params long[] experimentIds)
		{
		}

		public void PrepareInitialState()
		{
		}

		private ABTestsProjectEntity GetAbTestsProject()
		{
			return null;
		}

		private void SaveExperiment(long projectId, ABTestsExperimentJson json)
		{
		}

		private void SaveExperimentState(long userId, long experimentId)
		{
		}

		private long? UpdateExperiment(ABTestsExperimentEntity localEexperiment, ABTestsExperimentJson remoteExperiment)
		{
			return null;
		}

		private void UpdateExperimentState(long experimentId)
		{
		}

		private void DeleteExperiments(ABTestsExperimentEntity[] experiments)
		{
		}

		private void DeleteExperimentStates(ABTestsExperimentStateEntity[] experimentStates)
		{
		}

		private ABTestsExperimentEntity[] GetAllExperiments()
		{
			return null;
		}

		private ABTestsExperimentStateEntity[] GetExperimentStatesForActiveUser()
		{
			return null;
		}
	}
}
