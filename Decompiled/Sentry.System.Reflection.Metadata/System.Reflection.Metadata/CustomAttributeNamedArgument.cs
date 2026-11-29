namespace System.Reflection.Metadata;

internal readonly struct CustomAttributeNamedArgument<TType>
{
	public string? Name { get; } = null;

	public CustomAttributeNamedArgumentKind Kind { get; } = (CustomAttributeNamedArgumentKind)0;

	public TType Type { get; } = default;

	public object? Value { get; } = null;

	public CustomAttributeNamedArgument(string? name, CustomAttributeNamedArgumentKind kind, TType type, object? value)
	{
	}
}
