using System.Collections.Immutable;

namespace System.Reflection.Metadata;

internal readonly struct CustomAttributeValue<TType>
{
	public ImmutableArray<CustomAttributeTypedArgument<TType>> FixedArguments { get; } = default;

	public ImmutableArray<CustomAttributeNamedArgument<TType>> NamedArguments { get; } = default;

	public CustomAttributeValue(ImmutableArray<CustomAttributeTypedArgument<TType>> fixedArguments, ImmutableArray<CustomAttributeNamedArgument<TType>> namedArguments)
	{
	}
}
