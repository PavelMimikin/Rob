using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Class)]
	public class UMPropertyTypeAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly Type _003CPropertyType_003Ek__BackingField;

		public Type PropertyType
		{
			[CompilerGenerated]
			get
			{
				return _003CPropertyType_003Ek__BackingField;
			}
		}

		public UMPropertyTypeAttribute(Type propertyType)
		{
		}
	}
}
