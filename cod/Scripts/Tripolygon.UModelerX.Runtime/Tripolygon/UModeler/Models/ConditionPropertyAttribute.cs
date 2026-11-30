using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class ConditionPropertyAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string _003CPropertyName_003Ek__BackingField;

		public string PropertyName
		{
			[CompilerGenerated]
			get
			{
				return _003CPropertyName_003Ek__BackingField;
			}
		}

		public ConditionPropertyType Type { get; set; }

		public ConditionPropertyAttribute(string propertyName)
		{
		}
	}
}
