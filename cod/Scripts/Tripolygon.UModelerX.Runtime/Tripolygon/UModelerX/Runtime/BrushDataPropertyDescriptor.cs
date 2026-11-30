using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using Tripolygon.UModeler.Models;

namespace Tripolygon.UModelerX.Runtime
{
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

		[CompilerGenerated]
		private readonly TypeConverter _003CConverter_003Ek__BackingField;

		public override object DefaultValue
		{
			get
			{
				return null;
			}
		}

		public override Type SerializationType
		{
			get
			{
				return null;
			}
		}

		public override TypeConverter Converter
		{
			[CompilerGenerated]
			get
			{
				return _003CConverter_003Ek__BackingField;
			}
		}

		public BrushDataPropertyDescriptor(PropertyInfo propertyInfo)
			: base(null)
		{
		}
	}
}
