using System;
using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.Internal.Backends;
using DevToDev.Core.Internal.Backends.Json;
using DevToDev.Core.Internal.Backends.Json.ABTests;
using DevToDev.Core.Internal.Tools;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal interface IConfigService : IReleasable
	{
		event Func<Task> OnSdkConfigUpdate;

		event Func<Task> OnUserCountingTypeChange;

		event Func<Task> OnIdentifiersUpdate;

		event Func<RemoteConfigJson, Task> OnConfigUpdate;

		event Func<ABTestsInvolvedExperimentsJson, ABTestsSuitableExperiment[], Task> OnOfferUpdate;

		event Func<Task> OnOfferNoConnection;

		event Func<Error, Task> OnOfferUserChanged;

		void ReceivingSdkConfig();

		void ReceivingUserBackendIds();

		void ReceiveABConfig();

		void ReceiveABBackendOffers();
	}
}
