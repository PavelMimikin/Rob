using System.Collections.Generic;
using DevToDev.Core.External.Modules.ABTests;

namespace DevToDev.Core.Internal.Managers
{
	internal class ABTestsManager : IABTestsManager
	{
		public long? ExperimentsVersion { get; set; }

		public List<long> SuitableExperiments { get; set; }

		public IDictionary<string, RemoteConfigValue> Config { get; set; }

		public IDictionary<string, object> RemoteParams { get; set; }

		public IDictionary<string, object> DefaultParams { get; set; }

		public long? RemoteVersion { get; set; }

		public int CurrentUserLevel { get; set; }

		public IDictionary<string, ERemoteConfigSource> UpdatedKeys { get; set; }

		public bool IsConfigReseted { get; set; }
	}
}
