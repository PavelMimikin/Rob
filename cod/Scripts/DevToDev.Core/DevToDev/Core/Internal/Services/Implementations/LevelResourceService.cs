using System.Collections.Generic;
using DevToDev.Core.External.Modules.Analytics;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.Internal.Managers;
using DevToDev.Core.Internal.Storages;
using DevToDev.Core.Internal.Storages.Entries;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal sealed class LevelResourceService : ILevelResourceService, IReleasable
	{
		private IStateManager stateManager;

		private IRepository<LevelResourceEntry> levelResourceRepository;

		public LevelResourceService(IStateManager stateManager, IRepository<LevelResourceEntry> levelResourceRepository)
		{
		}

		public void ClearResources()
		{
		}

		public void AddSpentResources(IReadOnlyDictionary<string, int> resources)
		{
		}

		public void AddAccrualResource(EAccrualType type, string name, int amount)
		{
		}

		public IReadOnlyDictionary<string, long> GetSpentResources(long numberOfCurrencies)
		{
			return null;
		}

		public IReadOnlyDictionary<string, long> GetEarnedResources(long numberOfCurrencies)
		{
			return null;
		}

		public IReadOnlyDictionary<string, long> GetBoughtResources(long numberOfCurrencies)
		{
			return null;
		}

		private void AddResource(ResourceType type, string name, int amount)
		{
		}

		private IReadOnlyDictionary<string, long> GetResources(ResourceType type, long numberOfCurrencies)
		{
			return null;
		}

		public void Release()
		{
		}
	}
}
