using System;
using System.Collections.Generic;
using DevToDev.Analytics.ABTest;
using DevToDev.Analytics.Platform;
using DevToDev.Analytics.Storages.Data;
using DevToDev.Migration;
using DevToDev.Utils.Logger;
using JetBrains.Annotations;

namespace DevToDev.Analytics.Internal.Core
{
	internal class AnalyticsProxy : IPlatformAnalytics
	{
		private IPlatformAnalytics platformAnalytics;

		private readonly DTDMigrator migrator;

		private DTDIdentifiersListener onIdReceived;

		private Action onInitializationCompleted;

		private bool coppaControlEnable;

		private IPlatformAnalytics PlatformAnalytics
		{
			get
			{
				return null;
			}
		}

		public DTDLogLevel LogLevel
		{
			get
			{
				return DTDLogLevel.Unknown;
			}
			set
			{
			}
		}

		public void DestroySDK()
		{
		}

		private DTDLogLevel ConvertFromELogLevel(ELogLevel eLogLevel)
		{
			return DTDLogLevel.Unknown;
		}

		private ELogLevel ConvertToELogLevel(DTDLogLevel dtdLogLevel)
		{
			return ELogLevel.Unknown;
		}

		public void CoppaControlEnable()
		{
		}

		public void AdImpression(string network, double revenue, string placement, string unit)
		{
		}

		public void SetInitializationCompleteCallback(Action callback)
		{
		}

		public void ReplaceUserId(string fromUserId, string toUserId)
		{
		}

		public void Initialize(string appKey, DTDAnalyticsConfiguration analyticsConfiguration = null)
		{
		}

		private void SetCoreSettings()
		{
		}

		public void InitializeWithRemoteConfig(string appKey, IDTDRemoteConfigListener configListener)
		{
		}

		public void InitializeWithRemoteConfig(string appKey, DTDAnalyticsConfiguration analyticsConfiguration, IDTDRemoteConfigListener configListener)
		{
		}

		private void ResolveUserAndApplyRemoteConfig([NotNull] string userId, [NotNull] AppConfigRecord appConfig)
		{
		}

		private void SwitchToDefault(AppConfigRecord appConfig)
		{
		}

		private void SwitchUser(string toUserId, AppConfigRecord appConfig)
		{
		}

		private void RenameUserAndApply(AppConfigRecord config, string oldUserId, string newUserId, bool toDefault = false)
		{
		}

		private static void RenameActiveUser(string oldUserId, string newUserId, AppConfigRecord appConfig, bool toDefault = false)
		{
		}

		public void SetIdentifiersListener(DTDIdentifiersListener listener)
		{
		}

		public void SetUserId(string userId)
		{
		}

		public void SetSdkVersion(string version)
		{
		}

		public void GetLogLevel(Action<DTDLogLevel> onLogLevelCallback)
		{
		}

		public void CustomEvent(string eventName)
		{
		}

		public void CustomEvent(string eventName, DTDCustomEventParameters parameters)
		{
		}

		public void SetCurrentLevel(int level)
		{
		}

		public void SetTrackingAvailability(bool trackingValue)
		{
		}

		public void SetApplicationVersion(string version)
		{
		}

		public void GetApplicationVersion(Action<string> onGetApplicationVersionCallback)
		{
		}

		public void StartActivity()
		{
		}

		public void OnFocusChanged(bool state)
		{
		}

		public void StopActivity()
		{
		}

		public void GetDeviceId(Action<string> onDeviceIdCallback)
		{
		}

		public void GetCurrentLevel(Action<int> onGetCurrentLevelCallback)
		{
		}

		public void GetSdkVersion(Action<string> onGetSdkVersionCallback)
		{
		}

		public void GetTrackingAvailability(Action<bool> onGetTrackingAvailabilityCallback)
		{
		}

		public void GetUserId(Action<string> onGetUserIdCallback)
		{
		}

		public void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, Dictionary<string, int> resources)
		{
		}

		public void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, int purchasePrice, string purchaseCurrency)
		{
		}

		public void CurrencyAccrual(string currencyName, int currencyAmount, string source, DTDAccrualType accrualType)
		{
		}

		public void LevelUp(int level)
		{
		}

		public void LevelUp(int level, Dictionary<string, long> balance, Dictionary<string, long> spent, Dictionary<string, long> earned, Dictionary<string, long> bought)
		{
		}

		public void LevelUp(int level, Dictionary<string, long> resources)
		{
		}

		public void CurrentBalance(Dictionary<string, long> balance)
		{
		}

		public void Referrer(Dictionary<DTDReferralProperty, string> referrer)
		{
		}

		public void Tutorial(int step)
		{
		}

		public void StartProgressionEvent(string eventName, DTDStartProgressionEventParameters parameters = null)
		{
		}

		public void FinishProgressionEvent(string eventName, DTDFinishProgressionEventParameters parameters = null)
		{
		}

		public void SendBufferedEvents()
		{
		}

		public void SocialNetworkConnect(DTDSocialNetwork socialNetwork)
		{
		}

		public void SocialNetworkPost(DTDSocialNetwork socialNetwork, string reason)
		{
		}

		public void RealCurrencyPayment(string orderId, double price, string productId, string currencyCode)
		{
		}

		public void OnDebugMessage(Action<int, string> onDebugHandler)
		{
		}

		public void IsRestoreTransactionHistoryRequired(Action<bool> resultCallback)
		{
		}

		public string[] GetFallbackProxyUrls()
		{
			return null;
		}

		public void SetFallbackProxyUrls(string[] urls)
		{
		}
	}
}
