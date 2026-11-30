using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Extensibility;
using Sentry.Internal;
using Sentry.Protocol.Metrics;

namespace Sentry.Protocol.Envelopes
{
	[NullableContext(1)]
	[Nullable(0)]
	public sealed class EnvelopeItem : ISerializable, IDisposable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CBufferPayloadAsync_003Ed__30 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[Nullable(0)]
			public AsyncTaskMethodBuilder<MemoryStream> _003C_003Et__builder;

			[Nullable(0)]
			public EnvelopeItem _003C_003E4__this;

			[Nullable(0)]
			public IDiagnosticLogger logger;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			private MemoryStream _003Cbuffer_003E5__2;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CDeserializeAsync_003Ed__52 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[Nullable(0)]
			public AsyncTaskMethodBuilder<EnvelopeItem> _003C_003Et__builder;

			[Nullable(0)]
			public Stream stream;

			public CancellationToken cancellationToken;

			[Nullable(new byte[] { 0, 1, 2 })]
			private Dictionary<string, object> _003Cheader_003E5__2;

			[Nullable(0)]
			private ISerializable _003Cpayload_003E5__3;

			[Nullable(new byte[] { 0, 1, 1, 2 })]
			private ConfiguredTaskAwaitable<Dictionary<string, object>>.ConfiguredTaskAwaiter _003C_003Eu__1;

			[Nullable(new byte[] { 0, 1 })]
			private ConfiguredTaskAwaitable<ISerializable>.ConfiguredTaskAwaiter _003C_003Eu__2;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__3;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CDeserializeHeaderAsync_003Ed__50 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[Nullable(new byte[] { 0, 0, 1, 2 })]
			public AsyncTaskMethodBuilder<Dictionary<string, object>> _003C_003Et__builder;

			[Nullable(0)]
			public Stream stream;

			public CancellationToken cancellationToken;

			[Nullable(new byte[] { 0, 1 })]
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
			private void SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CDeserializePayloadAsync_003Ed__51 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[Nullable(0)]
			public AsyncTaskMethodBuilder<ISerializable> _003C_003Et__builder;

			[Nullable(new byte[] { 0, 1, 2 })]
			public IReadOnlyDictionary<string, object> header;

			[Nullable(0)]
			public Stream stream;

			public CancellationToken cancellationToken;

			[Nullable(new byte[] { 0, 1 })]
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
			private void SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSerializeAsync_003Ed__34 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public EnvelopeItem _003C_003E4__this;

			[Nullable(0)]
			public IDiagnosticLogger logger;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			public Stream stream;

			[Nullable(0)]
			private MemoryStream _003CpayloadBuffer_003E5__2;

			[Nullable(new byte[] { 0, 1 })]
			private ConfiguredTaskAwaitable<MemoryStream>.ConfiguredTaskAwaiter _003C_003Eu__1;

			[Nullable(0)]
			private MemoryStream _003C_003E7__wrap2;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSerializeHeaderAsync_003Ed__32 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public Stream stream;

			[Nullable(new byte[] { 0, 1, 2 })]
			public IReadOnlyDictionary<string, object> header;

			[Nullable(0)]
			public IDiagnosticLogger logger;

			public CancellationToken cancellationToken;

			private ConfiguredAsyncDisposable _003C_003E7__wrap1;

			[Nullable(0)]
			private object _003C_003E7__wrap2;

			private int _003C_003E7__wrap3;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ConfiguredValueTaskAwaiter _003C_003Eu__2;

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

		private const string TypeKey = "type";

		internal const string TypeValueEvent = "event";

		internal const string TypeValueFeedback = "feedback";

		internal const string TypeValueUserReport = "user_report";

		internal const string TypeValueTransaction = "transaction";

		internal const string TypeValueSpan = "span";

		internal const string TypeValueSession = "session";

		internal const string TypeValueCheckIn = "check_in";

		internal const string TypeValueAttachment = "attachment";

		internal const string TypeValueClientReport = "client_report";

		internal const string TypeValueProfile = "profile";

		internal const string TypeValueMetric = "statsd";

		internal const string TypeValueCodeLocations = "metric_meta";

		internal const string TypeValueLog = "log";

		internal const string TypeValueTraceMetric = "trace_metric";

		private const string LengthKey = "length";

		private const string FileNameKey = "filename";

		[Nullable(new byte[] { 1, 1, 2 })]
		[CompilerGenerated]
		private readonly IReadOnlyDictionary<string, object> _003CHeader_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ISerializable _003CPayload_003Ek__BackingField;

		[Nullable(new byte[] { 1, 1, 2 })]
		public IReadOnlyDictionary<string, object> Header
		{
			[CompilerGenerated]
			get
			{
				return _003CHeader_003Ek__BackingField;
			}
		}

		public ISerializable Payload
		{
			[CompilerGenerated]
			get
			{
				return _003CPayload_003Ek__BackingField;
			}
		}

		internal DataCategory DataCategory
		{
			get
			{
				return default(DataCategory);
			}
		}

		public EnvelopeItem([Nullable(new byte[] { 1, 1, 2 })] IReadOnlyDictionary<string, object> header, ISerializable payload)
		{
		}

		[NullableContext(2)]
		public string TryGetType()
		{
			return null;
		}

		public long? TryGetLength()
		{
			return null;
		}

		internal long? TryGetOrRecalculateLength()
		{
			return null;
		}

		[NullableContext(2)]
		public string TryGetFileName()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CBufferPayloadAsync_003Ed__30))]
		private Task<MemoryStream> BufferPayloadAsync([Nullable(2)] IDiagnosticLogger logger, CancellationToken cancellationToken)
		{
			return null;
		}

		private MemoryStream BufferPayload([Nullable(2)] IDiagnosticLogger logger)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSerializeHeaderAsync_003Ed__32))]
		private static Task SerializeHeaderAsync(Stream stream, [Nullable(new byte[] { 1, 1, 2 })] IReadOnlyDictionary<string, object> header, [Nullable(2)] IDiagnosticLogger logger, CancellationToken cancellationToken)
		{
			return null;
		}

		private static void SerializeHeader(Stream stream, [Nullable(new byte[] { 1, 1, 2 })] IReadOnlyDictionary<string, object> header, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[AsyncStateMachine(typeof(_003CSerializeAsync_003Ed__34))]
		public Task SerializeAsync(Stream stream, [Nullable(2)] IDiagnosticLogger logger, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		public void Serialize(Stream stream, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public void Dispose()
		{
		}

		public static EnvelopeItem FromEvent(SentryEvent @event)
		{
			return null;
		}

		public static EnvelopeItem FromFeedback(SentryEvent @event)
		{
			return null;
		}

		public static EnvelopeItem FromTransaction(SentryTransaction transaction)
		{
			return null;
		}

		internal static EnvelopeItem FromCodeLocations(CodeLocations codeLocations)
		{
			return null;
		}

		internal static EnvelopeItem FromMetric(Metric metric)
		{
			return null;
		}

		internal static EnvelopeItem FromProfileInfo(ISerializable source)
		{
			return null;
		}

		public static EnvelopeItem FromSession(SessionUpdate sessionUpdate)
		{
			return null;
		}

		public static EnvelopeItem FromCheckIn(SentryCheckIn checkIn)
		{
			return null;
		}

		public static EnvelopeItem FromAttachment(SentryAttachment attachment)
		{
			return null;
		}

		internal static EnvelopeItem FromAttachment(SentryAttachment attachment, Stream stream)
		{
			return null;
		}

		internal static EnvelopeItem FromClientReport(ClientReport report)
		{
			return null;
		}

		internal static EnvelopeItem FromLog(StructuredLog log)
		{
			return null;
		}

		internal static EnvelopeItem FromMetric(TraceMetric metric)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CDeserializeHeaderAsync_003Ed__50))]
		private static Task<Dictionary<string, object>> DeserializeHeaderAsync(Stream stream, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CDeserializePayloadAsync_003Ed__51))]
		private static Task<ISerializable> DeserializePayloadAsync(Stream stream, [Nullable(new byte[] { 1, 1, 2 })] IReadOnlyDictionary<string, object> header, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CDeserializeAsync_003Ed__52))]
		public static Task<EnvelopeItem> DeserializeAsync(Stream stream, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}
	}
}
