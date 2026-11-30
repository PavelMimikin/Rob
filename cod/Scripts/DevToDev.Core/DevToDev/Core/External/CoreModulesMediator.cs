using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using DevToDev.Core.External.Modules.ABTests;
using DevToDev.Core.External.Modules.Analytics;
using DevToDev.Core.External.Modules.AntiCheat;
using DevToDev.Core.External.Modules.Logging;
using DevToDev.Core.External.Modules.Manage;
using DevToDev.Core.External.Modules.UserCard;
using DevToDev.Core.External.Tools.Queue;
using DevToDev.Core.Internal.RemoteConfigStorage;

namespace DevToDev.Core.External
{
	internal static class CoreModulesMediator
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CDeinitialize_003Ed__22 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			private ITaskQueue _003Cqueue_003E5__2;

			private TaskAwaiter _003C_003Eu__1;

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

		private static IAnalyticsModule analytics;

		private static IABTestsModule abTests;

		private static IUserCardModule userCard;

		private static ILoggingModule logging;

		private static IManageModule manage;

		private static IAntiCheatModule antiCheat;

		private static IRemoteConfigStorage remoteConfigStorage;

		private static bool isCoppaControlEnabled;

		public static IAnalyticsModule Analytics
		{
			get
			{
				return null;
			}
		}

		public static IABTestsModule ABTests
		{
			get
			{
				return null;
			}
		}

		public static IUserCardModule UserCard
		{
			get
			{
				return null;
			}
		}

		public static IRemoteConfigStorage RemoteConfigStorage
		{
			get
			{
				return null;
			}
		}

		public static ILoggingModule Logging
		{
			get
			{
				return null;
			}
		}

		public static IManageModule Manage
		{
			get
			{
				return null;
			}
		}

		public static IAntiCheatModule AntiCheat
		{
			get
			{
				return null;
			}
		}

		[AsyncStateMachine(typeof(_003CDeinitialize_003Ed__22))]
		public static void Deinitialize()
		{
		}
	}
}
