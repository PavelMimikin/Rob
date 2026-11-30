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

namespace Sentry.Protocol.Metrics
{
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class Metric : ISentryJsonSerializable, ISerializable
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass21_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct _003C_003CSerializeAsync_003Eg__Write_007C0_003Ed : IAsyncStateMachine
			{
				public int _003C_003E1__state;

				public AsyncTaskMethodBuilder _003C_003Et__builder;

				[Nullable(0)]
				public _003C_003Ec__DisplayClass21_0 _003C_003E4__this;

				[Nullable(0)]
				public string content;

				private ConfiguredValueTaskAwaiter _003C_003Eu__1;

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

			[Nullable(0)]
			public Stream stream;

			public CancellationToken cancellationToken;

			[AsyncStateMachine(typeof(_003C_003CSerializeAsync_003Eg__Write_007C0_003Ed))]
			internal Task _003CSerializeAsync_003Eg__Write_007C0(string content)
			{
				return null;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSerializeAsync_003Ed__21 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public Stream stream;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			public Metric _003C_003E4__this;

			[Nullable(0)]
			private _003C_003Ec__DisplayClass21_0 _003C_003E8__1;

			[Nullable(new byte[] { 0, 1, 1 })]
			private IDictionary<string, string> _003Ctags_003E5__2;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			private TaskAwaiter _003C_003Eu__2;

			[Nullable(new byte[] { 0, 1 })]
			private IEnumerator<IConvertible> _003C_003E7__wrap2;

			private bool _003Cfirst_003E5__4;

			[Nullable(new byte[] { 0, 0, 1, 1 })]
			private IEnumerator<KeyValuePair<string, string>> _003C_003E7__wrap4;

			[Nullable(0)]
			private string _003Ckey_003E5__6;

			[Nullable(0)]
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
			private void SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[CompilerGenerated]
		private readonly SentryId _003CEventId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CKey_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DateTimeOffset _003CTimestamp_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MeasurementUnit? _003CUnit_003Ek__BackingField;

		[Nullable(new byte[] { 2, 1, 1 })]
		private IDictionary<string, string> _tags;

		public SentryId EventId
		{
			[CompilerGenerated]
			get
			{
				return _003CEventId_003Ek__BackingField;
			}
		}

		public string Key
		{
			[CompilerGenerated]
			get
			{
				return _003CKey_003Ek__BackingField;
			}
		}

		public DateTimeOffset Timestamp
		{
			[CompilerGenerated]
			get
			{
				return _003CTimestamp_003Ek__BackingField;
			}
		}

		public MeasurementUnit? Unit
		{
			[CompilerGenerated]
			get
			{
				return _003CUnit_003Ek__BackingField;
			}
		}

		public IDictionary<string, string> Tags
		{
			get
			{
				return null;
			}
		}

		private string StatsdType
		{
			get
			{
				return null;
			}
		}

		protected Metric()
		{
		}

		protected Metric(string key, MeasurementUnit? unit = null, [Nullable(new byte[] { 2, 1, 1 })] IDictionary<string, string> tags = null, DateTimeOffset? timestamp = null)
		{
		}

		public abstract void Add(double value);

		protected abstract void WriteValues(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger);

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		protected abstract IEnumerable<IConvertible> SerializedStatsdValues();

		[AsyncStateMachine(typeof(_003CSerializeAsync_003Ed__21))]
		public Task SerializeAsync(Stream stream, [Nullable(2)] IDiagnosticLogger logger, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		public void Serialize(Stream stream, [Nullable(2)] IDiagnosticLogger logger)
		{
		}
	}
}
