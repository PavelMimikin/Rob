using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Class)]
	public class UMPropertyDescriptorAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly Type _003CType_003Ek__BackingField;

		public Type Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		public UMPropertyDescriptorAttribute(Type type)
		{
		}
	}
}
