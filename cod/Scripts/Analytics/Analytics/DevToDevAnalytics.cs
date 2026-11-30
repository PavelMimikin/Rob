using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Analytics
{
	public class DevToDevAnalytics : IDisposable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public DevToDevAnalytics _003C_003E4__this;

			private Task<bool> _003CinitializationTask_003E5__2;

			private TaskAwaiter<Task> _003C_003Eu__1;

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

		private const float _initializationTimeout = 5f;

		private readonly string _token;

		private readonly string _appVersion;

		private bool _isInitialized;

		public DevToDevAnalytics(string token)
		{
		}

		[AsyncStateMachine(typeof(_003CInitialize_003Ed__5))]
		public Task Initialize()
		{
			return null;
		}

		public void SetUserId(string uid)
		{
		}

		public void SetCurrentLevel(int level)
		{
		}

		public void Dispose()
		{
		}
	}
}
