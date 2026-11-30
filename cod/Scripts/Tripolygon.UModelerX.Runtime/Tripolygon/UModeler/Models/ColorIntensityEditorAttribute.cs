using System;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Property)]
	public class ColorIntensityEditorAttribute : UMPropertyEditorAttribute
	{
		public ColorIntensityEditorAttribute()
			: base((string)null)
		{
		}
	}
}
