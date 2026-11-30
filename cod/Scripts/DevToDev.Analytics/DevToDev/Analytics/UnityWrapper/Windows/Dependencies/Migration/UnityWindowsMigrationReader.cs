using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DevToDev.Analytics.Unity;
using DevToDev.Core.External.Tools.Dispatcher;
using DevToDev.Core.Internal.Migrations;

namespace DevToDev.Analytics.UnityWrapper.Windows.Dependencies.Migration
{
	internal class UnityWindowsMigrationReader : ISdkMigrationReader
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CIsReadyToRead_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public UnityWindowsMigrationReader _003C_003E4__this;

			public string appKey;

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
		private struct _003CTryRead_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<DeviceMigrationData> _003C_003Et__builder;

			public UnityWindowsMigrationReader _003C_003E4__this;

			public string appKey;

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
		private struct _003CGetSourceDatabasePath_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

			public string appKey;

			public UnityWindowsMigrationReader _003C_003E4__this;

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

		private readonly IUnityMigrationDataParser dataParser;

		private readonly IMainThreadDispatcher mainThreadDispatcher;

		public UnityWindowsMigrationReader(IUnityMigrationDataParser dataParser, IMainThreadDispatcher mainThreadDispatcher)
		{
		}

		[AsyncStateMachine(typeof(_003CIsReadyToRead_003Ed__3))]
		public Task<bool> IsReadyToRead(string appKey)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CTryRead_003Ed__4))]
		public Task<DeviceMigrationData> TryRead(string appKey)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CGetSourceDatabasePath_003Ed__5))]
		private Task<string> GetSourceDatabasePath(string appKey)
		{
			return null;
		}
	}
}
