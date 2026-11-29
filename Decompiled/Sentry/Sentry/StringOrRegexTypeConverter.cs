using System;
using System.ComponentModel;
using System.Globalization;

namespace Sentry;

internal class StringOrRegexTypeConverter : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
	{
		return false;
	}

	public override object ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
	{
		return null;
	}
}
