using System.Collections.Immutable;

namespace System.Reflection.Metadata;

internal readonly struct EventAccessors
{
	private readonly int _adderRowId = 0;

	private readonly int _removerRowId = 0;

	private readonly int _raiserRowId = 0;

	private readonly ImmutableArray<MethodDefinitionHandle> _others = default;

	public MethodDefinitionHandle Adder => default;

	public MethodDefinitionHandle Remover => default;

	public MethodDefinitionHandle Raiser => default;

	public ImmutableArray<MethodDefinitionHandle> Others => default;

	internal EventAccessors(int adderRowId, int removerRowId, int raiserRowId, ImmutableArray<MethodDefinitionHandle> others)
	{
	}
}
