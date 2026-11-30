using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DevToDev.Core.Internal.Networks.Internal;
using DevToDev.Core.Internal.Networks.TransportClient;

namespace DevToDev.Core.Internal.Networks.Platform
{
	internal sealed class PlatformHttpClient : IPlatformHttpClient, IDisposable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSend_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<Response> _003C_003Et__builder;

			public PlatformHttpClient _003C_003E4__this;

			public HttpRequest httpRequestMessage;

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

		private readonly IHttpTransportClient httpTransportClient;

		private bool disposed;

		public PlatformHttpClient(IHttpTransportClient httpTransportClient)
		{
		}

		public IPlatformHttpRequest CreateRequest(RequestMethod method)
		{
			return null;
		}

		public void Dispose()
		{
		}

		[AsyncStateMachine(typeof(_003CSend_003Ed__5))]
		private Task<Response> Send(HttpRequest httpRequestMessage)
		{
			return null;
		}

		private void EnsureNotDisposed()
		{
		}
	}
}
