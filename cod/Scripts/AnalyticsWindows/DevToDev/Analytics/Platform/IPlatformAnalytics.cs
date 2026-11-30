using System;
using System.Collections.Generic;
using DevToDev.Analytics.ABTest;

namespace DevToDev.Analytics.Platform
{
	internal interface IPlatformAnalytics
	{
		DTDLogLevel LogLevel { get; set; }

		void CoppaControlEnable();

		void Initialize(string appKey, DTDAnalyticsConfiguration analyticsConfiguration = null);

		void InitializeWithRemoteConfig(string appKey, DTDAnalyticsConfiguration analyticsConfiguration, IDTDRemoteConfigListener configListener);

		void InitializeWithRemoteConfig(string appKey, IDTDRemoteConfigListener configListener);

		void SetUserId(string userId);

		void ReplaceUserId(string fromUserId, string toUserId);

		void SetCurrentLevel(int level);

		void SetTrackingAvailability(bool trackingValue);

		void GetDeviceId(Action<string> onDeviceIdCallback);

		void SetApplicationVersion(string version);

		void GetApplicationVersion(Action<string> onGetApplicationVersionCallback);

		void DestroySDK();

		void GetSdkVersion(Action<string> onGetSdkVersionCallback);

		void GetUserId(Action<string> onGetUserIdCallback);

		void GetCurrentLevel(Action<int> onGetCurrentLevelCallback);

		void GetTrackingAvailability(Action<bool> onGetTrackingAvailabilityCallback);

		void CustomEvent(string eventName, DTDCustomEventParameters parameters);

		void CustomEvent(string eventName);

		void CurrencyAccrual(string currencyName, int currencyAmount, string source, DTDAccrualType accrualType);

		void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, int purchasePrice, string purchaseCurrency);

		void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, Dictionary<string, int> resources);

		void LevelUp(int level, Dictionary<string, long> balance, Dictionary<string, long> spent, Dictionary<string, long> earned, Dictionary<string, long> bought);

		void LevelUp(int level, Dictionary<string, long> resources);

		void LevelUp(int level);

		void CurrentBalance(Dictionary<string, long> balance);

		void SetSdkVersion(string version);

		void StartActivity();

		void StopActivity();

		void OnFocusChanged(bool state);

		void StartProgressionEvent(string eventName, DTDStartProgressionEventParameters parameters = null);

		void FinishProgressionEvent(string eventName, DTDFinishProgressionEventParameters parameters = null);

		void RealCurrencyPayment(string orderId, double price, string productId, string currencyCode);

		void Tutorial(int step);

		void SocialNetworkConnect(DTDSocialNetwork socialNetwork);

		void SocialNetworkPost(DTDSocialNetwork socialNetwork, string reason);

		void Referrer(Dictionary<DTDReferralProperty, string> referrerData);

		void SendBufferedEvents();

		void SetInitializationCompleteCallback(Action callback);

		void SetIdentifiersListener(DTDIdentifiersListener listener);

		void AdImpression(string network, double revenue, string placement, string unit);

		void OnDebugMessage(Action<int, string> onDebugHandler);

		void IsRestoreTransactionHistoryRequired(Action<bool> resultCallback);

		string[] GetFallbackProxyUrls();

		void SetFallbackProxyUrls(string[] urls);
	}
}
