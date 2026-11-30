using System;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Property)]
	public class SelectionGridEditorAttribute : UMPropertyEditorAttribute
	{
		public int ColumnCount { get; set; }

		public int RowCount { get; set; }

		public SelectionGridEditorAttribute()
			: base((string)null)
		{
		}
	}
}
