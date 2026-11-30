using System;

namespace Tripolygon.UModeler.Models
{
	public interface IUMPropertyAttribute
	{
		string Name { get; }

		string DisplayName { get; set; }

		string Comment { get; set; }

		string ShortcutID { get; set; }

		int Order { get; set; }

		string[] DepenencyProperties { get; set; }

		string Category { get; set; }

		object DefaultValue { get; set; }

		Type DescriptorType { get; set; }

		string OtherKey { get; set; }

		string DescriptorTypeName { get; set; }

		string Key { get; set; }

		bool IsLazy { get; set; }
	}
}
