using System;

namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets.Property)]
public class UMPropertyEditorAttribute : Attribute
{
	public string EditorTypeName { get; }

	public Type EditorType => null;

	public UMPropertyEditorAttribute(string editorTypeName)
	{
	}

	public UMPropertyEditorAttribute(Type editorType)
	{
	}
}
