using System.Collections.Immutable;

namespace System.Reflection.Metadata;

internal readonly struct MethodSignature<TType> where TType : notnull
{
	public SignatureHeader Header { get; } = default;

	public TType ReturnType { get; } = default;

	public int RequiredParameterCount { get; } = 0;

	public int GenericParameterCount { get; } = 0;

	public ImmutableArray<TType> ParameterTypes { get; } = default;

	public MethodSignature(SignatureHeader header, TType returnType, int requiredParameterCount, int genericParameterCount, ImmutableArray<TType> parameterTypes)
	{
	}
}
