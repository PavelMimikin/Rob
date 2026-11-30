using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol.Metrics
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class CounterMetric : Metric
	{
		[CompilerGenerated]
		private sealed class _003CSerializedStatsdValues_003Ed__8 : IEnumerable<IConvertible>, IEnumerable, IEnumerator<IConvertible>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private IConvertible _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			[Nullable(0)]
			public CounterMetric _003C_003E4__this;

			IConvertible IEnumerator<IConvertible>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CSerializedStatsdValues_003Ed__8(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<IConvertible> IEnumerable<IConvertible>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		public double Value { get; private set; }

		public CounterMetric()
		{
		}

		public CounterMetric(string key, double value, MeasurementUnit? unit = null, [Nullable(new byte[] { 2, 1, 1 })] IDictionary<string, string> tags = null, DateTimeOffset? timestamp = null)
		{
		}

		public override void Add(double value)
		{
		}

		protected override void WriteValues(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[IteratorStateMachine(typeof(_003CSerializedStatsdValues_003Ed__8))]
		protected override IEnumerable<IConvertible> SerializedStatsdValues()
		{
			return null;
		}
	}
}
