using System.Collections.Generic;
using DevToDev.Core.External.Modules.Analytics;
using DevToDev.Core.External.Tools.Inject;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal interface ILevelResourceService : IReleasable
	{
		void ClearResources();

		void AddSpentResources(IReadOnlyDictionary<string, int> resources);

		void AddAccrualResource(EAccrualType type, string name, int amount);

		IReadOnlyDictionary<string, long> GetSpentResources(long numberOfCurrencies);

		IReadOnlyDictionary<string, long> GetEarnedResources(long numberOfCurrencies);

		IReadOnlyDictionary<string, long> GetBoughtResources(long numberOfCurrencies);
	}
}
