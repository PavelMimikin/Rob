using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace DevToDev.Analytics.UnityWrapper.Windows
{
	internal static class DTDAnalytics
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetTestProxyUrl_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Action<string> onResult;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetTestCustomUrl_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Action<string> onResult;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetFallbackProxyUrls_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Action<string[]> onResult;

			private ConfiguredTaskAwaitable<string[]>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetDeviceId_003Ed__20 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

			private TaskAwaiter<string> _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetApplicationVersion_003Ed__21 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

			private TaskAwaiter<string> _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetTrackingAvailability_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			private TaskAwaiter<bool> _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetUserId_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

			private TaskAwaiter<string> _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetCurrentLevel_003Ed__28 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<int> _003C_003Et__builder;

			private TaskAwaiter<int> _003C_003Eu__1;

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

		public static string SdkFolderPath
		{
			get
			{
				return null;
			}
		}

		public static DTDLogLevel LogLevel
		{
			get
			{
				return DTDLogLevel.Unknown;
			}
			set
			{
			}
		}

		static DTDAnalytics()
		{
		}

		public static void SetLogMessageEventHandler(Action<DTDLogLevel, object, string> handler)
		{
		}

		public static void SetSdkVersion(string version)
		{
		}

		public static void SetExcludeMigrationVersion(string version)
		{
		}

		public static void SetTestProxyUrl(string url)
		{
		}

		[AsyncStateMachine(typeof(_003CGetTestProxyUrl_003Ed__7))]
		public static void GetTestProxyUrl(Action<string> onResult)
		{
		}

		public static void SetTestCustomUrl(string url)
		{
		}

		[AsyncStateMachine(typeof(_003CGetTestCustomUrl_003Ed__9))]
		public static void GetTestCustomUrl(Action<string> onResult)
		{
		}

		public static void SetFallbackProxyUrls(string[] urls)
		{
		}

		[AsyncStateMachine(typeof(_003CGetFallbackProxyUrls_003Ed__11))]
		public static void GetFallbackProxyUrls(Action<string[]> onResult)
		{
		}

		public static void TestLogs()
		{
		}

		public static void SetInitializationCompleteCallback(Action callback)
		{
		}

		public static void SetUserCountingListener(DTDUserCountingListener listener)
		{
		}

		public static void SetIdentifiersListener(DTDIdentifiersListener listener)
		{
		}

		public static string GetSdkVersion()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CGetDeviceId_003Ed__20))]
		public static Task<string> GetDeviceId()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CGetApplicationVersion_003Ed__21))]
		public static Task<string> GetApplicationVersion()
		{
			return null;
		}

		public static void SetApplicationVersion(string version)
		{
		}

		[AsyncStateMachine(typeof(_003CGetTrackingAvailability_003Ed__23))]
		public static Task<bool> GetTrackingAvailability()
		{
			return null;
		}

		public static void SetTrackingAvailability(bool trackingValue)
		{
		}

		[AsyncStateMachine(typeof(_003CGetUserId_003Ed__25))]
		public static Task<string> GetUserId()
		{
			return null;
		}

		public static void SetUserId(string value)
		{
		}

		public static void ReplaceUserId(string fromUserId, string toUserId)
		{
		}

		[AsyncStateMachine(typeof(_003CGetCurrentLevel_003Ed__28))]
		public static Task<int> GetCurrentLevel()
		{
			return null;
		}

		public static void SetCurrentLevel(int level)
		{
		}

		public static void Initialize(string appKey)
		{
		}

		public static void Initialize(string appKey, DTDAnalyticsConfiguration analyticsConfiguration)
		{
		}

		public static void InitializeWithRemoteConfig(string appKey, IDTDRemoteConfigListener abConfigListener)
		{
		}

		public static void InitializeWithRemoteConfig(string appKey, DTDAnalyticsConfiguration analyticsConfiguration, IDTDRemoteConfigListener abConfigListener)
		{
		}

		public static void Deinitialize()
		{
		}

		public static void StartActivity()
		{
		}

		public static void StopActivity()
		{
		}

		public static void SendBufferedEvents()
		{
		}

		public static void CustomEvent(string eventName)
		{
		}

		public static void CustomEvent(string eventName, DTDCustomEventParameters parameters)
		{
		}

		public static void StartProgressionEvent(string eventName)
		{
		}

		public static void StartProgressionEvent(string eventName, DTDStartProgressionEventParameters parameters)
		{
		}

		public static void FinishProgressionEvent(string eventName)
		{
		}

		public static void FinishProgressionEvent(string eventName, DTDFinishProgressionEventParameters parameters)
		{
		}

		public static void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, int purchasePrice, string purchaseCurrency)
		{
		}

		public static void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, IDictionary<string, int> resources)
		{
		}

		public static void CurrencyAccrual(string currencyName, int currencyAmount, string source, DTDAccrualType accrualType)
		{
		}

		public static void Tutorial(int step)
		{
		}

		public static void LevelUp(int level)
		{
		}

		public static void LevelUp(int level, IDictionary<string, long> resources)
		{
		}

		public static void CurrentBalance(IDictionary<string, long> balance)
		{
		}

		public static void RealCurrencyPayment(string orderId, double price, string productId, string currencyCode)
		{
		}

		public static void SocialNetworkConnect(DTDSocialNetwork socialNetwork)
		{
		}

		public static void SocialNetworkPost(DTDSocialNetwork socialNetwork, string reason)
		{
		}

		public static void Referrer(IDictionary<DTDReferralProperty, string> referrer)
		{
		}

		public static void AdImpression(string network, double revenue, string placement, string unit)
		{
		}

		internal static bool GetCountingFlagInternal()
		{
			return false;
		}

		internal static string GetActiveUserIdInternal()
		{
			return null;
		}

		internal static IDictionary<string, int> GetUsersDataInternal()
		{
			return null;
		}

		internal static DTDRemoteConfigCollection GetRemoteConfigInternal()
		{
			return null;
		}

		private static void SetupABConfigListener(IDTDRemoteConfigListener abConfigListener)
		{
		}
	}
}
