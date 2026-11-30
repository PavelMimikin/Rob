using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Sentry.Internal.Http
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class GzipBufferedRequestBodyHandler : DelegatingHandler
	{
		[NullableContext(0)]
		internal class BufferedStreamContent : StreamContent
		{
			[CompilerGenerated]
			private readonly long _003CContentLength_003Ek__BackingField;

			internal long ContentLength
			{
				[CompilerGenerated]
				get
				{
					return _003CContentLength_003Ek__BackingField;
				}
			}

			[NullableContext(1)]
			public BufferedStreamContent(Stream stream, long contentLength, HttpContentHeaders headers)
				: base(null)
			{
			}

			protected override bool TryComputeLength(out long length)
			{
				length = default(long);
				return false;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendAsync_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[Nullable(0)]
			public AsyncTaskMethodBuilder<HttpResponseMessage> _003C_003Et__builder;

			[Nullable(0)]
			public HttpRequestMessage request;

			[Nullable(0)]
			public GzipBufferedRequestBodyHandler _003C_003E4__this;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			private MemoryStream _003CmemoryStream_003E5__2;

			[Nullable(0)]
			private GZipStream _003C_003E7__wrap2;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			[Nullable(0)]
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
			private void SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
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
}
