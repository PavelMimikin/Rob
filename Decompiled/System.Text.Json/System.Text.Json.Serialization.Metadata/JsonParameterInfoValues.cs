using System.ComponentModel;

namespace System.Text.Json.Serialization.Metadata;

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class JsonParameterInfoValues
{
	public string Name { get; set; }

	public Type ParameterType { get; set; }

	public int Position { get; set; }

	public bool HasDefaultValue { get; set; }

	public object? DefaultValue { get; set; }

	public bool IsNullable { get; set; }

	public bool IsMemberInitializer { get; set; }
}
