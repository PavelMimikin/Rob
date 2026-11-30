using System.Collections.Generic;
using DevToDev.Core.External.Modules.ABTests;
using DevToDev.Core.Internal.Domain.Entities.ABTests;
using DevToDev.Core.Internal.Domain.Models.ABTests;
using DevToDev.Core.Internal.Managers;
using DevToDev.Core.Internal.Storages;

namespace DevToDev.Core.Internal.Services.ABTests
{
	internal class UserConfigService : IUserConfigService
	{
		private readonly IStateManager stateManager;

		private readonly IABTestsManager abTestsManager;

		private readonly IRepository<ABTestsExperimentEntity> abTestsExperimentRepository;

		private readonly IRepository<RemoteConfigParameters> remoteConfigParametersRepository;

		public IDictionary<string, object> DefaultParams
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public UserConfigService(IStateManager stateManager, IABTestsManager abTestsManager, IRepository<ABTestsExperimentEntity> abTestsExperimentRepository, IRepository<RemoteConfigParameters> remoteConfigParametersRepository)
		{
		}

		public void SetCurrentUserLevel(int? level)
		{
		}

		public int GetCurrentUserLevel()
		{
			return 0;
		}

		public void ResetParametersToLocal()
		{
		}

		public void ResetParametersToDefaults()
		{
		}

		public IDictionary<string, RemoteConfigValue> GetConfig()
		{
			return null;
		}

		public IDictionary<string, RemoteConfigValue> GetConfigWithoutTestingExperiment()
		{
			return null;
		}

		public IDictionary<string, RemoteConfigValue> GetTestExperimentConfig(ABTestsExperimentMarkerEntity marker)
		{
			return null;
		}

		public IDictionary<string, object> GetUserConfig()
		{
			return null;
		}

		public IDictionary<string, ERemoteConfigSource> GetChangedConfigParams()
		{
			return null;
		}

		public bool ToRemoteConfigParameters(ABTestsExperimentMarkerEntity marker = null)
		{
			return false;
		}

		private RemoteConfigParameters GetRemoteParameters()
		{
			return null;
		}

		private object CastValue(object original, string remote)
		{
			return null;
		}

		private ABTestsExperimentEntity[] GetAllExperiments()
		{
			return null;
		}

		private Dictionary<string, RemoteConfigValue> GetLocalRemoteParameters()
		{
			return null;
		}

		private void UpdateConfigState(IDictionary<string, RemoteConfigValue> config)
		{
		}

		private static bool IsEmptyArrayValue(object value)
		{
			return false;
		}
	}
}
