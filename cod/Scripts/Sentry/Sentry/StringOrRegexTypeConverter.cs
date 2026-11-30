using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class StringOrRegexTypeConverter : TypeConverter
	{
		public override bool CanConvertFrom([Nullable(2)] ITypeDescriptorContext context, Type sourceType)
		{
			return false;
		}

		public override object ConvertFrom([Nullable(2)] ITypeDescriptorContext context, [Nullable(2)] CultureInfo culture, object value)
		{
			return null;
		}
	}
}
