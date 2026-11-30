using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Property)]
	public class UMPropertyEditorAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string _003CEditorTypeName_003Ek__BackingField;

		public string EditorTypeName
		{
			[CompilerGenerated]
			get
			{
				return _003CEditorTypeName_003Ek__BackingField;
			}
		}

		public Type EditorType
		{
			get
			{
				return null;
			}
		}

		public UMPropertyEditorAttribute(string editorTypeName)
		{
		}

		public UMPropertyEditorAttribute(Type editorType)
		{
		}
	}
}
