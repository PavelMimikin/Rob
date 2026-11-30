using System;
using System.Collections.Generic;
using DevToDev.Analytics.ABTest;

namespace DevToDev.Analytics
{
	public static class DTDAnalytics
	{
		public static void CoppaControlEnable()
		{
		}

		public static void IsRestoreTransactionHistoryRequired(Action<bool> resultCallback)
		{
		}

		public static void AdImpression(string network, double revenue, string placement, string unit)
		{
		}

		public static void SetInitializationCompleteCallback(Action callback)
		{
		}

		public static void ReplaceUserId(string fromUserId, string toUserId)
		{
		}

		public static void Initialize(string appKey)
		{
		}

		public static void Initialize(string appKey, DTDAnalyticsConfiguration analyticsConfiguration)
		{
		}

		public static void SetIdentifiersListener(DTDIdentifiersListener listener)
		{
		}

		public static void InitializeWithRemoteConfig(string appKey, IDTDRemoteConfigListener configListener)
		{
		}

		public static void InitializeWithRemoteConfig(string appKey, DTDAnalyticsConfiguration analyticsConfiguration, IDTDRemoteConfigListener configListener)
		{
		}

		public static void SetUserId(string userId)
		{
		}

		public static void SetLogLevel(DTDLogLevel logLevel)
		{
		}

		public static void GetLogLevel(Action<DTDLogLevel> onLogLevelCallback)
		{
		}

		public static void CustomEvent(string eventName, DTDCustomEventParameters parameters)
		{
		}

		public static void CustomEvent(string eventName)
		{
		}

		public static void SetCurrentLevel(int level)
		{
		}

		public static void SetTrackingAvailability(bool trackingValue)
		{
		}

		public static void SetApplicationVersion(string version)
		{
		}

		public static void GetApplicationVersion(Action<string> onGetApplicationVersionCallback)
		{
		}

		public static void StartActivity()
		{
		}

		internal static void OnFocusChanged(bool state)
		{
		}

		public static void StopActivity()
		{
		}

		public static void GetDeviceId(Action<string> onDeviceIdCallback)
		{
		}

		public static void GetCurrentLevel(Action<int> onGetCurrentLevelCallback)
		{
		}

		public static void GetSdkVersion(Action<string> onGetSdkVersionCallback)
		{
		}

		public static void GetTrackingAvailability(Action<bool> onGetTrackingAvailabilityCallback)
		{
		}

		public static void GetUserId(Action<string> onGetUserIdCallback)
		{
		}

		public static void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, Dictionary<string, int> resources)
		{
		}

		public static void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, int purchasePrice, string purchaseCurrency)
		{
		}

		public static void CurrencyAccrual(string currencyName, int currencyAmount, string source, DTDAccrualType accrualType)
		{
		}

		public static void LevelUp(int level)
		{
		}

		public static void LevelUp(int level, Dictionary<string, long> balance, Dictionary<string, long> spent, Dictionary<string, long> earned, Dictionary<string, long> bought)
		{
		}

		public static void LevelUp(int level, Dictionary<string, long> resources)
		{
		}

		public static void CurrentBalance(Dictionary<string, long> balance)
		{
		}

		public static void Referrer(Dictionary<DTDReferralProperty, string> referrer)
		{
		}

		public static void Tutorial(int step)
		{
		}

		public static void StartProgressionEvent(string eventName, DTDStartProgressionEventParameters parameters)
		{
		}

		public static void StartProgressionEvent(string eventName)
		{
		}

		public static void FinishProgressionEvent(string eventName, DTDFinishProgressionEventParameters parameters)
		{
		}

		public static void FinishProgressionEvent(string eventName)
		{
		}

		public static void SendBufferedEvents()
		{
		}

		public static void SocialNetworkConnect(DTDSocialNetwork socialNetwork)
		{
		}

		public static void SocialNetworkPost(DTDSocialNetwork socialNetwork, string reason)
		{
		}

		public static void RealCurrencyPayment(string orderId, double price, string productId, string currencyCode)
		{
		}

		public static string[] GetFallbackProxyUrls()
		{
			return null;
		}

		public static void SetFallbackProxyUrls(string[] urls)
		{
		}
	}
}
