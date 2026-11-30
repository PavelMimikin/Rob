using System;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Property)]
	public class UMPropertyAttribute : Attribute, IUMPropertyAttribute
	{
		private string name;

		public string Name
		{
			get
			{
				return null;
			}
		}

		public string DisplayName { get; set; }

		public string Comment { get; set; }

		public string ShortcutID { get; set; }

		public int Order { get; set; }

		public string[] DepenencyProperties { get; set; }

		public string Category { get; set; }

		public object DefaultValue { get; set; }

		public Type DescriptorType
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string OtherKey { get; set; }

		public string DescriptorTypeName { get; set; }

		public string Key { get; set; }

		public bool IsLazy { get; set; }

		public UMPropertyAttribute()
		{
		}

		public UMPropertyAttribute(string name)
		{
		}
	}
}
