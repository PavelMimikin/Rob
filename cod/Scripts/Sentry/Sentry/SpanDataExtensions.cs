using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class SpanDataExtensions
	{
		public static void SetMeasurement(this ISpanData spanData, string name, int value, MeasurementUnit unit = default(MeasurementUnit))
		{
		}

		public static void SetMeasurement(this ISpanData spanData, string name, long value, MeasurementUnit unit = default(MeasurementUnit))
		{
		}

		[CLSCompliant(false)]
		public static void SetMeasurement(this ISpanData spanData, string name, ulong value, MeasurementUnit unit = default(MeasurementUnit))
		{
		}

		public static void SetMeasurement(this ISpanData spanData, string name, double value, MeasurementUnit unit = default(MeasurementUnit))
		{
		}
	}
}
