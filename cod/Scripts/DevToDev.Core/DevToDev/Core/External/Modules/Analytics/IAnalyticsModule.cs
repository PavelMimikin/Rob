using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DevToDev.Core.External.Modules.Logging;
using DevToDev.Core.External.Tools.Inject;

namespace DevToDev.Core.External.Modules.Analytics
{
	internal interface IAnalyticsModule : IReleasable
	{
		bool IsInitialized { get; }

		string GetSdkFolderPath();

		string GetSdkVersion();

		bool GetCountingFlagInternal();

		string GetActiveUserIdInternal();

		IDictionary<string, int> GetUsersDataInternal();

		Task SetIdentifiersListener(Action<long> listener);

		Task SetInitializationCompleteCallback(Action callback);

		Task SetUserCountingListener(Action<bool> listener);

		Task<string> GetDeviceId();

		Task<string> GetApplicationVersion();

		Task SetApplicationVersion(string applicationVersion);

		Task<string> GetUserId();

		Task SetUserId(string userId);

		Task ReplaceUserId(string fromUserId, string toUserId);

		Task<int> GetCurrentLevel();

		Task SetCurrentLevel(int level);

		Task<bool> GetTrackingAvailability();

		Task SetTrackingAvailability(bool value);

		Task CoppaControlEnable();

		Task Initialize(string appKey, string platformKey, ELogLevel logLevel, int? currentLevel, string userId, string applicationVersion, bool? trackingAvailable);

		Task SendBufferedEvents();

		Task StartActivity();

		Task StopActivity();

		Task CustomEvent(string eventName, IReadOnlyDictionary<string, object> parameters);

		Task StartProgressionEvent(string eventName, int? difficulty, string source);

		Task FinishProgressionEvent(string eventName, bool successfulCompletion, int duration, IReadOnlyDictionary<string, long> spent, IReadOnlyDictionary<string, long> earned);

		Task VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, int purchasePrice, string purchaseCurrency);

		Task VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, IReadOnlyDictionary<string, int> purchasePrice);

		Task CurrencyAccrual(EAccrualType type, string source, string name, int amount);

		Task Tutorial(int step);

		Task LevelUp(int level, IReadOnlyDictionary<string, long> balances);

		Task CurrentBalance(IReadOnlyDictionary<string, long> balance);

		Task RealCurrencyPayment(string orderId, double price, string productId, string currencyCode);

		Task SocialNetworkConnect(string socialNetwork);

		Task SocialNetworkPost(string socialNetwork, string postReason);

		Task Referrer(IReadOnlyDictionary<EReferralProperty, string> utmData);

		Task AdImpression(string network, double revenue, string placement, string unit);
	}
}
