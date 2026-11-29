using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Sentry.Internal.Http;

internal class GzipRequestBodyHandler : DelegatingHandler
{
	internal class GzipContent : HttpContent
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSerializeToStreamAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Stream stream;

			public GzipContent _003C_003E4__this;

			private GZipStream _003C_003E7__wrap1;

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
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly HttpContent _content;

		private readonly CompressionLevel _compressionLevel;

		public GzipContent(HttpContent content, CompressionLevel compressionLevel)
		{
		}

		protected override bool TryComputeLength(out long length)
		{
			length = default;
			return false;
		}

		[AsyncStateMachine(typeof(_003CSerializeToStreamAsync_003Ed__4))]
		protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
		{
			return null;
		}
	}

	private const string Gzip = "gzip";

	private readonly CompressionLevel _compressionLevel;

	public GzipRequestBodyHandler(HttpMessageHandler innerHandler, CompressionLevel compressionLevel)
	{
	}

	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		return null;
	}
}
