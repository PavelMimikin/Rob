using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Sentry.Internal.Http;

internal class GzipBufferedRequestBodyHandler : DelegatingHandler
{
	internal class BufferedStreamContent : StreamContent
	{
		internal long ContentLength { get; }

		public BufferedStreamContent(Stream stream, long contentLength, HttpContentHeaders headers)
			: base(null)
		{
		}

		protected override bool TryComputeLength(out long length)
		{
			length = default;
			return false;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<HttpResponseMessage> _003C_003Et__builder;

		public HttpRequestMessage request;

		public GzipBufferedRequestBodyHandler _003C_003E4__this;

		public CancellationToken cancellationToken;

		private MemoryStream _003CmemoryStream_003E5__2;

		private GZipStream _003C_003E7__wrap2;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__2;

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

	private const string Gzip = "gzip";

	private readonly CompressionLevel _compressionLevel;

	public GzipBufferedRequestBodyHandler(HttpMessageHandler innerHandler, CompressionLevel compressionLevel)
	{
	}

	[AsyncStateMachine(typeof(_003CSendAsync_003Ed__3))]
	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		return null;
	}
}
