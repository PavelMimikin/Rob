using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol
{
	[NullableContext(1)]
	[Nullable(0)]
	public sealed class Measurement : ISentryJsonSerializable
	{
		[CompilerGenerated]
		private readonly object _003CValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MeasurementUnit _003CUnit_003Ek__BackingField;

		public object Value
		{
			[CompilerGenerated]
			get
			{
				return _003CValue_003Ek__BackingField;
			}
		}

		public MeasurementUnit Unit
		{
			[CompilerGenerated]
			get
			{
				return _003CUnit_003Ek__BackingField;
			}
		}

		private Measurement(object value, MeasurementUnit unit)
		{
		}

		internal Measurement(int value, MeasurementUnit unit = default(MeasurementUnit))
		{
		}

		internal Measurement(long value, MeasurementUnit unit = default(MeasurementUnit))
		{
		}

		internal Measurement(ulong value, MeasurementUnit unit = default(MeasurementUnit))
		{
		}

		internal Measurement(double value, MeasurementUnit unit = default(MeasurementUnit))
		{
		}

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public static Measurement FromJson(JsonElement json)
		{
			return null;
		}
	}
}
