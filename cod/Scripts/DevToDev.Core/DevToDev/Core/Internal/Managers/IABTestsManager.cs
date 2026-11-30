using System.Collections.Generic;
using DevToDev.Core.External.Modules.ABTests;

namespace DevToDev.Core.Internal.Managers
{
	internal interface IABTestsManager
	{
		long? ExperimentsVersion { get; set; }

		List<long> SuitableExperiments { get; set; }

		IDictionary<string, RemoteConfigValue> Config { get; set; }

		IDictionary<string, object> RemoteParams { get; set; }

		IDictionary<string, object> DefaultParams { get; set; }

		long? RemoteVersion { get; set; }

		int CurrentUserLevel { get; set; }

		IDictionary<string, ERemoteConfigSource> UpdatedKeys { get; set; }

		bool IsConfigReseted { get; set; }
	}
}
