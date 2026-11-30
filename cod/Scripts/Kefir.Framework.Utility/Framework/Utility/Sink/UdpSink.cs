using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Framework.Utility.Sink
{
	public class UdpSink : ISink, IDisposable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CWrite_003Ed__2 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncValueTaskMethodBuilder _003C_003Et__builder;

			public UdpSink _003C_003E4__this;

			public ReadOnlyMemory<byte> message;

			private ConfiguredValueTaskAwaiter<int> _003C_003Eu__1;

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

		[Nullable(1)]
		private readonly Socket _socket;

		[NullableContext(1)]
		public UdpSink(EndPoint endPoint)
		{
		}

		[AsyncStateMachine(typeof(_003CWrite_003Ed__2))]
		public ValueTask Write(ReadOnlyMemory<byte> message)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ValueTask);
		}

		public void Dispose()
		{
		}
	}
}
