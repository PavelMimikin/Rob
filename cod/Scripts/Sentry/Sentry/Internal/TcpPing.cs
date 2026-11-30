using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class TcpPing : IPing
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CIsAvailableAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[Nullable(0)]
			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			[Nullable(0)]
			public TcpPing _003C_003E4__this;

			[Nullable(0)]
			private TcpClient _003CtcpClient_003E5__2;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly Ping _ping;

		public TcpPing(string hostToCheck, int portToCheck = 443)
		{
		}

		[AsyncStateMachine(typeof(_003CIsAvailableAsync_003Ed__4))]
		public Task<bool> IsAvailableAsync(CancellationToken cancellationToken)
		{
			return null;
		}
	}
}
