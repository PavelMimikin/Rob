using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Extensibility;
using Sentry.Infrastructure;
using Sentry.Protocol.Envelopes;

namespace Sentry.Internal.Http;

internal class EnvelopeHttpContent : SerializableHttpContent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSerializeToStreamAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public EnvelopeHttpContent _003C_003E4__this;

		public Stream stream;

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

	private readonly Envelope _envelope;

	private readonly IDiagnosticLogger? _logger;

	private readonly ISystemClock _clock;

	public EnvelopeHttpContent(Envelope envelope, IDiagnosticLogger? logger, ISystemClock clock)
	{
	}

	[AsyncStateMachine(typeof(_003CSerializeToStreamAsync_003Ed__4))]
	protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
	{
		return null;
	}

	protected override void SerializeToStream(Stream stream, TransportContext? context, CancellationToken cancellationToken)
	{
	}

	protected override bool TryComputeLength(out long length)
	{
		length = default;
		return false;
	}
}
