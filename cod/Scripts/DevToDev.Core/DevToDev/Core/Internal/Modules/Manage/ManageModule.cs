using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DevToDev.Core.External.Modules.Manage;
using DevToDev.Core.External.Tools.Queue;

namespace DevToDev.Core.Internal.Modules.Manage
{
	internal class ManageModule : IManageModule
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetTestProxyUrl_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

			public ManageModule _003C_003E4__this;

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
		private struct _003CGetTestCustomUrl_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

			public ManageModule _003C_003E4__this;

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
		private struct _003CGetFallbackProxyUrls_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<string[]> _003C_003Et__builder;

			public ManageModule _003C_003E4__this;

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

		private readonly ITaskQueue mainQueue;

		public string SdkVersion
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string ExcludeMigrationVersion
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ManageModule(ITaskQueue mainQueue)
		{
		}

		public void SetTestProxyUrl(string url)
		{
		}

		[AsyncStateMachine(typeof(_003CGetTestProxyUrl_003Ed__9))]
		public Task<string> GetTestProxyUrl()
		{
			return null;
		}

		public void SetTestCustomUrl(string url)
		{
		}

		[AsyncStateMachine(typeof(_003CGetTestCustomUrl_003Ed__11))]
		public Task<string> GetTestCustomUrl()
		{
			return null;
		}

		public void SetFallbackProxyUrls(string[] urls)
		{
		}

		[AsyncStateMachine(typeof(_003CGetFallbackProxyUrls_003Ed__13))]
		public Task<string[]> GetFallbackProxyUrls()
		{
			return null;
		}

		public void TestLogs()
		{
		}

		public void TestString(string value)
		{
		}
	}
}
