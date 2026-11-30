using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Class)]
	public class UMPropertyGroupAttribute : Attribute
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

		public string Category { get; set; }

		public UMPropertyGroupAttribute()
		{
		}

		public UMPropertyGroupAttribute(string name)
		{
		}

		public UMPropertyGroupAttribute(Type type)
		{
		}
	}
}
