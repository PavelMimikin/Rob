using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using DevToDev.Analytics.ABTest;

namespace DevToDev.Analytics.Platform.Windows
{
	internal class Analytics : IPlatformAnalytics
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass18_0
		{
			public Action<string> onDeviceIdCallback;

			public string deviceId;

			internal void _003CGetDeviceId_003Eb__0()
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetDeviceId_003Ed__18 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Action<string> onDeviceIdCallback;

			private _003C_003Ec__DisplayClass18_0 _003C_003E8__1;

			private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass19_0
		{
			public Action<string> onGetApplicationVersionCallback;

			public string applicationVersion;

			internal void _003CGetApplicationVersion_003Eb__0()
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetApplicationVersion_003Ed__19 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Action<string> onGetApplicationVersionCallback;

			private _003C_003Ec__DisplayClass19_0 _003C_003E8__1;

			private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass21_0
		{
			public Action<string> onGetUserIdCallback;

			public string userId;

			internal void _003CGetUserId_003Eb__0()
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetUserId_003Ed__21 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Action<string> onGetUserIdCallback;

			private _003C_003Ec__DisplayClass21_0 _003C_003E8__1;

			private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass22_0
		{
			public Action<int> onGetCurrentLevelCallback;

			public int level;

			internal void _003CGetCurrentLevel_003Eb__0()
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetCurrentLevel_003Ed__22 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Action<int> onGetCurrentLevelCallback;

			private _003C_003Ec__DisplayClass22_0 _003C_003E8__1;

			private ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass23_0
		{
			public Action<long> onGetCurrentLevelCallback;

			public int currentLevel;

			internal void _003CGetCurrentLevel_003Eb__0()
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetCurrentLevel_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Action<long> onGetCurrentLevelCallback;

			private _003C_003Ec__DisplayClass23_0 _003C_003E8__1;

			private ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass24_0
		{
			public Action<bool> onGetTrackingAvailabilityCallback;

			public bool trackingAvailability;

			internal void _003CGetTrackingAvailability_003Eb__0()
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetTrackingAvailability_003Ed__24 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Action<bool> onGetTrackingAvailabilityCallback;

			private _003C_003Ec__DisplayClass24_0 _003C_003E8__1;

			private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static string[] fallbackUrls;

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

		static Analytics()
		{
		}

		public void StartPushService()
		{
		}

		public void DestroySDK()
		{
		}

		public void CoppaControlEnable()
		{
		}

		public void Initialize(string appKey)
		{
		}

		public void Initialize(string appKey, DTDAnalyticsConfiguration analyticsConfiguration)
		{
		}

		public void InitializeWithRemoteConfig(string appKey, DTDAnalyticsConfiguration analyticsConfiguration, IDTDRemoteConfigListener configListener)
		{
		}

		public void InitializeWithRemoteConfig(string appKey, IDTDRemoteConfigListener configListener)
		{
		}

		private static void SetUserCountingListener()
		{
		}

		private static void OnChangedUserCounting(bool userCounting)
		{
		}

		public void SetUserId(string userId)
		{
		}

		public void ReplaceUserId(string fromUserId, string toUserId)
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

		[AsyncStateMachine(typeof(_003CGetDeviceId_003Ed__18))]
		public void GetDeviceId(Action<string> onDeviceIdCallback)
		{
		}

		[AsyncStateMachine(typeof(_003CGetApplicationVersion_003Ed__19))]
		public void GetApplicationVersion(Action<string> onGetApplicationVersionCallback)
		{
		}

		public void GetSdkVersion(Action<string> onGetSdkVersionCallback)
		{
		}

		[AsyncStateMachine(typeof(_003CGetUserId_003Ed__21))]
		public void GetUserId(Action<string> onGetUserIdCallback)
		{
		}

		[AsyncStateMachine(typeof(_003CGetCurrentLevel_003Ed__22))]
		public void GetCurrentLevel(Action<int> onGetCurrentLevelCallback)
		{
		}

		[AsyncStateMachine(typeof(_003CGetCurrentLevel_003Ed__23))]
		public void GetCurrentLevel(Action<long> onGetCurrentLevelCallback)
		{
		}

		[AsyncStateMachine(typeof(_003CGetTrackingAvailability_003Ed__24))]
		public void GetTrackingAvailability(Action<bool> onGetTrackingAvailabilityCallback)
		{
		}

		public void CustomEvent(string eventName, DTDCustomEventParameters parameters)
		{
		}

		public void CustomEvent(string eventName)
		{
		}

		public void CurrencyAccrual(string currencyName, int currencyAmount, string source, DTDAccrualType accrualType)
		{
		}

		public void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, int purchasePrice, string purchaseCurrency)
		{
		}

		public void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, Dictionary<string, int> resources)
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

		public void SetSdkVersion(string version)
		{
		}

		public void LevelUp(int level)
		{
		}

		public void OnFocusChanged(bool state)
		{
		}

		public void StartActivity()
		{
		}

		public void StopActivity()
		{
		}

		public void StartProgressionEvent(string eventName, DTDStartProgressionEventParameters parameters)
		{
		}

		public void StartProgressionEvent(string eventName)
		{
		}

		public void FinishProgressionEvent(string eventName, DTDFinishProgressionEventParameters parameters)
		{
		}

		public void FinishProgressionEvent(string eventName)
		{
		}

		public void RealCurrencyPayment(string orderId, double price, string productionId, string currencyCode)
		{
		}

		public void Tutorial(int step)
		{
		}

		public void SocialNetworkConnect(DTDSocialNetwork socialNetwork)
		{
		}

		public void SocialNetworkPost(DTDSocialNetwork socialNetwork, string reason)
		{
		}

		public void Referrer(Dictionary<DTDReferralProperty, string> referrerData)
		{
		}

		public void SendBufferedEvents()
		{
		}

		public void SetInitializationCompleteCallback(Action callback)
		{
		}

		public void SetIdentifiersListener(DTDIdentifiersListener listener)
		{
		}

		public void AdImpression(string network, double revenue, string placement, string unit)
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
