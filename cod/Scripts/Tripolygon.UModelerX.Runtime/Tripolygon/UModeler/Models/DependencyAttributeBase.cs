using System;

namespace Tripolygon.UModeler.Models
{
	public abstract class DependencyAttributeBase : Attribute
	{
		public bool SupressWarning { get; set; }

		public int Order { get; set; }
	}
}
