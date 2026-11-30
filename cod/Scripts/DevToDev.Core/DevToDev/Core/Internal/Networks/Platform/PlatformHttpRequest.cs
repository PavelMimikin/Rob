using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using DevToDev.Core.Internal.Networks.Internal;
using DevToDev.Core.Internal.Networks.TransportClient;

namespace DevToDev.Core.Internal.Networks.Platform
{
	internal sealed class PlatformHttpRequest : IPlatformHttpRequest
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSend_003Ed__8 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<Response> _003C_003Et__builder;

			public PlatformHttpRequest _003C_003E4__this;

			private HttpRequest _003ChttpRequestMessage_003E5__2;

			private StringBuilder _003CtraceMessageBuilder_003E5__3;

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

		private const string CONTENT_TYPE_HEADER_NAME = "Content-Type";

		private readonly PlatformHttpRequestSendDelegate httpRequestSendDelegate;

		private readonly HttpMethod httpMethod;

		private Uri requestUri;

		private BaseRequestContent requestContent;

		public PlatformHttpRequest(PlatformHttpRequestSendDelegate httpRequestSendDelegate, RequestMethod method)
		{
		}

		public void SetUri(Uri uri)
		{
		}

		public void SetContent(BaseRequestContent content)
		{
		}

		[AsyncStateMachine(typeof(_003CSend_003Ed__8))]
		public Task<Response> Send()
		{
			return null;
		}
	}
}
