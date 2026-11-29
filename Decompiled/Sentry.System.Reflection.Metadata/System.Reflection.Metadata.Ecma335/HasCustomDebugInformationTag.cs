using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335;

internal static class HasCustomDebugInformationTag
{
	internal const int NumberOfBits = 5;

	internal const int LargeRowSize = 2048;

	internal const uint MethodDef = 0u;

	internal const uint Field = 1u;

	internal const uint TypeRef = 2u;

	internal const uint TypeDef = 3u;

	internal const uint Param = 4u;

	internal const uint InterfaceImpl = 5u;

	internal const uint MemberRef = 6u;

	internal const uint Module = 7u;

	internal const uint DeclSecurity = 8u;

	internal const uint Property = 9u;

	internal const uint Event = 10u;

	internal const uint StandAloneSig = 11u;

	internal const uint ModuleRef = 12u;

	internal const uint TypeSpec = 13u;

	internal const uint Assembly = 14u;

	internal const uint AssemblyRef = 15u;

	internal const uint File = 16u;

	internal const uint ExportedType = 17u;

	internal const uint ManifestResource = 18u;

	internal const uint GenericParam = 19u;

	internal const uint GenericParamConstraint = 20u;

	internal const uint MethodSpec = 21u;

	internal const uint Document = 22u;

	internal const uint LocalScope = 23u;

	internal const uint LocalVariable = 24u;

	internal const uint LocalConstant = 25u;

	internal const uint Import = 26u;

	internal const uint TagMask = 31u;

	internal const uint InvalidTokenType = uint.MaxValue;

	internal static uint[] TagToTokenTypeArray;

	internal const TableMask TablesReferenced = TableMask.Module | TableMask.TypeRef | TableMask.TypeDef | TableMask.Field | TableMask.MethodDef | TableMask.Param | TableMask.InterfaceImpl | TableMask.MemberRef | TableMask.DeclSecurity | TableMask.StandAloneSig | TableMask.Event | TableMask.Property | TableMask.ModuleRef | TableMask.TypeSpec | TableMask.Assembly | TableMask.AssemblyRef | TableMask.File | TableMask.ExportedType | TableMask.ManifestResource | TableMask.GenericParam | TableMask.MethodSpec | TableMask.GenericParamConstraint | TableMask.Document | TableMask.LocalScope | TableMask.LocalVariable | TableMask.LocalConstant | TableMask.ImportScope;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static EntityHandle ConvertToHandle(uint taggedReference)
	{
		return default;
	}

	internal static uint ConvertToTag(EntityHandle handle)
	{
		return 0u;
	}
}
