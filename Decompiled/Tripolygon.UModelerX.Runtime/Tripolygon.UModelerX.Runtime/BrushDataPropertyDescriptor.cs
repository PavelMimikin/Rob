using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using Tripolygon.UModeler.Models;

namespace Tripolygon.UModelerX.Runtime;

public class BrushDataPropertyDescriptor : UMPropertyDescriptor
{
	[UMPropertyTypeConverter(typeof(BrushData))]
	private class BrushDataConverter : TypeConverter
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

	public BrushDataPropertyDescriptor(PropertyInfo propertyInfo)
		: base(null)
	{
	}
}
