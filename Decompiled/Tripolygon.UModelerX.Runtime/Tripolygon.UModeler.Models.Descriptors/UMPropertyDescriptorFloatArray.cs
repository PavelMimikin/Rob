using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using Tripolygon.UModelerX.Runtime;

namespace Tripolygon.UModeler.Models.Descriptors;

public class UMPropertyDescriptorFloatArray : UMPropertyDescriptor
{
	[UMPropertyTypeConverter(typeof(SerializableFloatArray))]
	private class FloatArrayConverter : TypeConverter
	{
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			return null;
		}

		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return false;
		}

		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			return null;
		}
	}

	public override object DefaultValue => null;

	public override Type SerializationType => null;

	public override TypeConverter Converter { get; }

	public UMPropertyDescriptorFloatArray(PropertyInfo propertyInfo)
		: base(null)
	{
	}
}
