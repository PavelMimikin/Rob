using System.Collections.Generic;
using DevToDev.Core.External.Modules.Analytics;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.Internal.Domain.Entities;
using DevToDev.Core.Internal.Managers;
using DevToDev.Core.Internal.Storages;
using DevToDev.Core.Internal.Storages.Entries;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal class CurrencyAccrualService : ICurrencyAccrualService, IReleasable
	{
		private IStateManager stateManager;

		private IRepository<UserEntry> userRepository;

		private IRepository<CurrencyAccrualInfoEntry> currencyAccrualInfoRepository;

		private IRepository<CurrencyAccrualEntry> currencyAccrualRepository;

		public CurrencyAccrualService(IStateManager stateManager, IRepository<UserEntry> userRepository, IRepository<CurrencyAccrualInfoEntry> currencyAccrualInfoRepository, IRepository<CurrencyAccrualEntry> currencyAccrualRepository)
		{
		}

		public void Release()
		{
		}

		public CurrencyAccrualsEntity GetCurrencyAccruals(long numberOfCurrencies)
		{
			return null;
		}

		public void AddCurrencyAccrual(EAccrualType type, string source, string name, int amount)
		{
		}

		public void ClearCurrencyAccruals()
		{
		}

		public CurrencyAccrualsEntity[] GetCurrencyAccrualsOfInactiveUsers(long numberOfCurrencies)
		{
			return null;
		}

		public void ClearCurrencyAccrualsOfInactiveUsers()
		{
		}

		private CurrencyAccrualInfoEntry GetCurrencyAccrualsInfo(UserEntry userEntry)
		{
			return null;
		}

		private void ClearCurrencyAccrualsOfUser(UserEntry userEntry)
		{
		}

		private void UpdateCurrencyAccrualsInfo(UserEntry userEntry)
		{
		}

		private IReadOnlyDictionary<string, IReadOnlyDictionary<string, long>> GetResources(UserEntry userEntry, EAccrualType type, long numberOfCurrencies)
		{
			return null;
		}
	}
}
