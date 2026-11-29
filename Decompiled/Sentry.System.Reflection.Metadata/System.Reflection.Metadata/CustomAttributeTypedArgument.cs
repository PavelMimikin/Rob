namespace System.Reflection.Metadata;

internal readonly struct CustomAttributeTypedArgument<TType> where TType : notnull
{
	public TType Type { get; } = default;

	public object? Value { get; } = null;

	public CustomAttributeTypedArgument(TType type, object? value)
	{
	}
}
