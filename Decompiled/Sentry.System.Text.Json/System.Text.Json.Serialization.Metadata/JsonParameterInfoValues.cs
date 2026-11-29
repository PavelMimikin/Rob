using System.ComponentModel;

namespace System.Text.Json.Serialization.Metadata;

[EditorBrowsable(EditorBrowsableState.Never)]
internal sealed class JsonParameterInfoValues
{
	public string Name { get; set; }

	public Type ParameterType { get; set; }

	public int Position { get; set; }

	public bool HasDefaultValue { get; set; }

	public object? DefaultValue { get; set; }
}
