using System.Collections.Immutable;

namespace System.Reflection.Metadata;

internal readonly struct PropertyAccessors
{
	private readonly int _getterRowId = 0;

	private readonly int _setterRowId = 0;

	private readonly ImmutableArray<MethodDefinitionHandle> _others = default;

	public MethodDefinitionHandle Getter => default;

	public MethodDefinitionHandle Setter => default;

	public ImmutableArray<MethodDefinitionHandle> Others => default;

	internal PropertyAccessors(int getterRowId, int setterRowId, ImmutableArray<MethodDefinitionHandle> others)
	{
	}
}
