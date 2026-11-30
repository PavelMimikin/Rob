using DevToDev.Core.External.Modules.Analytics;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.Internal.Domain.Entities;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal interface ICurrencyAccrualService : IReleasable
	{
		CurrencyAccrualsEntity GetCurrencyAccruals(long numberOfCurrencies);

		void AddCurrencyAccrual(EAccrualType type, string source, string name, int amount);

		void ClearCurrencyAccruals();

		CurrencyAccrualsEntity[] GetCurrencyAccrualsOfInactiveUsers(long numberOfCurrencies);

		void ClearCurrencyAccrualsOfInactiveUsers();
	}
}
