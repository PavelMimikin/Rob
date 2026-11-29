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
using Sentry.Protocol.Envelopes;

namespace Sentry.Protocol.Metrics;

internal abstract class Metric : ISentryJsonSerializable, ISerializable
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass21_0
	{
		public Stream stream;

		public CancellationToken cancellationToken;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSerializeAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Stream stream;

		public CancellationToken cancellationToken;

		public Metric _003C_003E4__this;

		private _003C_003Ec__DisplayClass21_0 _003C_003E8__1;

		private IDictionary<string, string> _003Ctags_003E5__2;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

		private IEnumerator<IConvertible> _003C_003E7__wrap2;

		private bool _003Cfirst_003E5__4;

		private IEnumerator<KeyValuePair<string, string>> _003C_003E7__wrap4;

		private string _003Ckey_003E5__6;

		private string _003Cvalue_003E5__7;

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

	private IDictionary<string, string>? _tags;

	public SentryId EventId { get; }

	public string Key { get; }

	public DateTimeOffset Timestamp { get; }

	public MeasurementUnit? Unit { get; }

	public IDictionary<string, string> Tags => null;

	private string StatsdType => null;

	protected Metric()
	{
	}

	protected Metric(string key, MeasurementUnit? unit = null, IDictionary<string, string>? tags = null, DateTimeOffset? timestamp = null)
	{
	}

	public abstract void Add(double value);

	protected abstract void WriteValues(Utf8JsonWriter writer, IDiagnosticLogger? logger);

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	protected abstract IEnumerable<IConvertible> SerializedStatsdValues();

	[AsyncStateMachine(typeof(_003CSerializeAsync_003Ed__21))]
	public Task SerializeAsync(Stream stream, IDiagnosticLogger? logger, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	public void Serialize(Stream stream, IDiagnosticLogger? logger)
	{
	}
}
