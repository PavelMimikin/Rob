using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DevToDev.Core.Internal.Networks.Platform;

namespace DevToDev.Core.Internal.Networks.Internal
{
	internal sealed class Request : IRequest
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSend_003Ed__2 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<Response> _003C_003Et__builder;

			public Request _003C_003E4__this;

			private ConfiguredTaskAwaitable<Response>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		private readonly IPlatformHttpRequest platformHttpRequest;

		public Request(IPlatformHttpRequest platformHttpRequest)
		{
		}

		[AsyncStateMachine(typeof(_003CSend_003Ed__2))]
		public Task<Response> Send()
		{
			return null;
		}
	}
}
