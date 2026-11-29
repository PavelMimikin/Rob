using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Extensibility;
using Sentry.Infrastructure;
using Sentry.Internal;
using Sentry.Protocol.Metrics;

namespace Sentry.Protocol.Envelopes;

public sealed class Envelope : ISerializable, IDisposable
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDeserializeAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<Envelope> _003C_003Et__builder;

		public Stream stream;

		public CancellationToken cancellationToken;

		private IReadOnlyDictionary<string, object?> _003Cheader_003E5__2;

		private List<EnvelopeItem> _003Citems_003E5__3;

		private ConfiguredTaskAwaitable<IReadOnlyDictionary<string, object?>>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<EnvelopeItem>.ConfiguredTaskAwaiter _003C_003Eu__2;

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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDeserializeHeaderAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IReadOnlyDictionary<string, object?>> _003C_003Et__builder;

		public Stream stream;

		public CancellationToken cancellationToken;

		private ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSerializeAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Envelope _003C_003E4__this;

		public Stream stream;

		public IDiagnosticLogger logger;

		public ISystemClock clock;

		public CancellationToken cancellationToken;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private IEnumerator<EnvelopeItem> _003C_003E7__wrap1;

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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSerializeHeaderAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Stream stream;

		public Envelope _003C_003E4__this;

		public ISystemClock clock;

		public IDiagnosticLogger logger;

		public CancellationToken cancellationToken;

		private Utf8JsonWriter _003C_003E7__wrap1;

		private object _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ValueTaskAwaiter _003C_003Eu__2;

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

	private SentryId? _eventId;

	private static readonly IReadOnlyDictionary<string, string?> SdkHeader;

	private static readonly IReadOnlyDictionary<string, object?> DefaultHeader;

	public IReadOnlyDictionary<string, object?> Header { get; }

	public IReadOnlyList<EnvelopeItem> Items { get; }

	public Envelope(IReadOnlyDictionary<string, object?> header, IReadOnlyList<EnvelopeItem> items)
	{
	}

	private Envelope(SentryId? eventId, IReadOnlyDictionary<string, object?> header, IReadOnlyList<EnvelopeItem> items)
	{
	}

	public SentryId? TryGetEventId()
	{
		return null;
	}

	internal SentryId? TryGetEventId(IDiagnosticLogger? logger)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CSerializeHeaderAsync_003Ed__11))]
	private Task SerializeHeaderAsync(Stream stream, IDiagnosticLogger? logger, ISystemClock clock, CancellationToken cancellationToken)
	{
		return null;
	}

	private void SerializeHeader(Stream stream, IDiagnosticLogger? logger, ISystemClock clock)
	{
	}

	public Task SerializeAsync(Stream stream, IDiagnosticLogger? logger, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CSerializeAsync_003Ed__14))]
	internal Task SerializeAsync(Stream stream, IDiagnosticLogger? logger, ISystemClock clock, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	public void Serialize(Stream stream, IDiagnosticLogger? logger)
	{
	}

	internal void Serialize(Stream stream, IDiagnosticLogger? logger, ISystemClock clock)
	{
	}

	public void Dispose()
	{
	}

	private static Dictionary<string, object> CreateHeader(SentryId eventId, int extraCapacity = 0)
	{
		return null;
	}

	private static Dictionary<string?, object?>? CreateHeader(SentryId eventId, DynamicSamplingContext? dsc)
	{
		return null;
	}

	public static Envelope FromEvent(SentryEvent @event, IDiagnosticLogger? logger = null, IReadOnlyCollection<SentryAttachment>? attachments = null, SessionUpdate? sessionUpdate = null)
	{
		return null;
	}

	private static void AddEnvelopeItemFromAttachment(List<EnvelopeItem> items, SentryAttachment attachment, IDiagnosticLogger? logger)
	{
	}

	public static Envelope FromFeedback(SentryEvent @event, IDiagnosticLogger? logger = null, IReadOnlyCollection<SentryAttachment>? attachments = null, SessionUpdate? sessionUpdate = null)
	{
		return null;
	}

	public static Envelope FromTransaction(SentryTransaction transaction)
	{
		return null;
	}

	internal static Envelope FromCodeLocations(CodeLocations codeLocations)
	{
		return null;
	}

	internal static Envelope FromMetrics(IEnumerable<Metric> metrics)
	{
		return null;
	}

	public static Envelope FromSession(SessionUpdate sessionUpdate)
	{
		return null;
	}

	public static Envelope FromCheckIn(SentryCheckIn checkIn)
	{
		return null;
	}

	internal static Envelope FromClientReport(ClientReport clientReport)
	{
		return null;
	}

	internal static Envelope FromAttachment(SentryId eventId, SentryAttachment attachment, IDiagnosticLogger? logger = null)
	{
		return null;
	}

	internal static Envelope FromLog(StructuredLog log)
	{
		return null;
	}

	internal static Envelope FromMetric(TraceMetric metric)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CDeserializeHeaderAsync_003Ed__34))]
	private static Task<IReadOnlyDictionary<string, object>> DeserializeHeaderAsync(Stream stream, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CDeserializeAsync_003Ed__35))]
	public static Task<Envelope> DeserializeAsync(Stream stream, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	internal Envelope WithItem(EnvelopeItem item)
	{
		return null;
	}
}
