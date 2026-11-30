using System;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DevToDev.Core.Internal.Networks.TransportClient;

namespace DevToDev.Core.Internal.Networks
{
	internal class DefaultTransportClient : IHttpTransportClient, IDisposable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendAsync_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<Response> _003C_003Et__builder;

			public HttpRequest request;

			public DefaultTransportClient _003C_003E4__this;

			private HttpRequestMessage _003ChttpRequestMessage_003E5__2;

			private HttpResponseMessage _003Cresponse_003E5__3;

			private string _003CcontentAsString_003E5__4;

			private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__2;

			private ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter _003C_003Eu__3;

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

		private const string CONTENT_TYPE_HEADER_NAME = "Content-Type";

		private readonly HttpClient httpClient;

		private bool disposed;

		[AsyncStateMachine(typeof(_003CSendAsync_003Ed__3))]
		public Task<Response> SendAsync(HttpRequest request)
		{
			return null;
		}

		public void Dispose()
		{
		}

		private void Dispose(bool disposing)
		{
		}
	}
}
