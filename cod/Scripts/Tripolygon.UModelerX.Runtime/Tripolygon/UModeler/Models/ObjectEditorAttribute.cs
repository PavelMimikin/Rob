using System;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public class ObjectEditorAttribute : UMPropertyEditorAttribute
	{
		public bool AllowSceneObjects { get; set; }

		public Type ObjectType
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string ObjectTypeName { get; set; }

		public ObjectEditorAttribute()
			: base((string)null)
		{
		}
	}
}
