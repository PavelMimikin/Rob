using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335;

internal static class TypeOrMethodDefTag
{
	internal const int NumberOfBits = 1;

	internal const int LargeRowSize = 32768;

	internal const uint TypeDef = 0u;

	internal const uint MethodDef = 1u;

	internal const uint TagMask = 1u;

	internal const uint TagToTokenTypeByteVector = 1538u;

	internal const TableMask TablesReferenced = TableMask.TypeDef | TableMask.MethodDef;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static EntityHandle ConvertToHandle(uint typeOrMethodDef)
	{
		return default;
	}

	internal static uint ConvertTypeDefRowIdToTag(TypeDefinitionHandle typeDef)
	{
		return 0u;
	}

	internal static uint ConvertMethodDefToTag(MethodDefinitionHandle methodDef)
	{
		return 0u;
	}
}
