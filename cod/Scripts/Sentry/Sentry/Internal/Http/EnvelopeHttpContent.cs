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

namespace Sentry.Internal.Http
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class EnvelopeHttpContent : SerializableHttpContent
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSerializeToStreamAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public EnvelopeHttpContent _003C_003E4__this;

			[Nullable(0)]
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
			private void SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly Envelope _envelope;

		[Nullable(2)]
		private readonly IDiagnosticLogger _logger;

		private readonly ISystemClock _clock;

		public EnvelopeHttpContent(Envelope envelope, [Nullable(2)] IDiagnosticLogger logger, ISystemClock clock)
		{
		}

		[AsyncStateMachine(typeof(_003CSerializeToStreamAsync_003Ed__4))]
		protected override Task SerializeToStreamAsync(Stream stream, [Nullable(2)] TransportContext context)
		{
			return null;
		}

		protected override void SerializeToStream(Stream stream, [Nullable(2)] TransportContext context, CancellationToken cancellationToken)
		{
		}

		protected override bool TryComputeLength(out long length)
		{
			length = default(long);
			return false;
		}
	}
}
