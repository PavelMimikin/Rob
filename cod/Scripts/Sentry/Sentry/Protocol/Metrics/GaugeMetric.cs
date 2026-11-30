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
	internal class GaugeMetric : Metric
	{
		[CompilerGenerated]
		private sealed class _003CSerializedStatsdValues_003Ed__27 : IEnumerable<IConvertible>, IEnumerable, IEnumerator<IConvertible>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private IConvertible _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			[Nullable(0)]
			public GaugeMetric _003C_003E4__this;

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
			public _003CSerializedStatsdValues_003Ed__27(int _003C_003E1__state)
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

		[CompilerGenerated]
		private readonly double _003CFirst_003Ek__BackingField;

		public double Value { get; private set; }

		public double First
		{
			[CompilerGenerated]
			get
			{
				return _003CFirst_003Ek__BackingField;
			}
		}

		public double Min { get; private set; }

		public double Max { get; private set; }

		public double Sum { get; private set; }

		public double Count { get; private set; }

		public GaugeMetric()
		{
		}

		public GaugeMetric(string key, double value, MeasurementUnit? unit = null, [Nullable(new byte[] { 2, 1, 1 })] IDictionary<string, string> tags = null, DateTimeOffset? timestamp = null)
		{
		}

		public override void Add(double value)
		{
		}

		protected override void WriteValues(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[IteratorStateMachine(typeof(_003CSerializedStatsdValues_003Ed__27))]
		protected override IEnumerable<IConvertible> SerializedStatsdValues()
		{
			return null;
		}
	}
}
