using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime
{
	[AttributeUsage(AttributeTargets.Class)]
	public class UMXModifierAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string _003CName_003Ek__BackingField;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public Type DescriptorType { get; set; }

		public string DocumentUrl { get; set; }

		public UMXModifierAttribute()
		{
		}

		public UMXModifierAttribute(string name)
		{
		}
	}
}
