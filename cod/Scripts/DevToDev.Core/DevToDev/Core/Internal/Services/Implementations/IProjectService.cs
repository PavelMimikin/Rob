using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.Internal.Backends.Responses.Config;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal interface IProjectService : IReleasable
	{
		bool IsUserCounting { get; set; }

		bool IsRefererSent { get; set; }

		long CountForRequest { get; }

		long ServerTime { get; }

		long SavedTime { get; set; }

		bool TrackingAvailable { get; set; }

		ExcludeEvents GetExcludeEvents();

		void Initialize(string appKey);

		bool IsRealCurrencyPaymentMarked(string orderId);

		void MarkRealCurrencyPayment(string orderId);

		long GetNumberOfCurrencies();

		long GetUserCardKeyCount();

		void UpdateValidator();

		string GetApplicationVersion();
	}
}
