using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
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

		[Nullable(1)]
		internal static uint[] TagToTokenTypeArray;

		internal const System.Reflection.Metadata.Ecma335.TableMask TablesReferenced = System.Reflection.Metadata.Ecma335.TableMask.Module | System.Reflection.Metadata.Ecma335.TableMask.TypeRef | System.Reflection.Metadata.Ecma335.TableMask.TypeDef | System.Reflection.Metadata.Ecma335.TableMask.Field | System.Reflection.Metadata.Ecma335.TableMask.MethodDef | System.Reflection.Metadata.Ecma335.TableMask.Param | System.Reflection.Metadata.Ecma335.TableMask.InterfaceImpl | System.Reflection.Metadata.Ecma335.TableMask.MemberRef | System.Reflection.Metadata.Ecma335.TableMask.DeclSecurity | System.Reflection.Metadata.Ecma335.TableMask.StandAloneSig | System.Reflection.Metadata.Ecma335.TableMask.Event | System.Reflection.Metadata.Ecma335.TableMask.Property | System.Reflection.Metadata.Ecma335.TableMask.ModuleRef | System.Reflection.Metadata.Ecma335.TableMask.TypeSpec | System.Reflection.Metadata.Ecma335.TableMask.Assembly | System.Reflection.Metadata.Ecma335.TableMask.AssemblyRef | System.Reflection.Metadata.Ecma335.TableMask.File | System.Reflection.Metadata.Ecma335.TableMask.ExportedType | System.Reflection.Metadata.Ecma335.TableMask.ManifestResource | System.Reflection.Metadata.Ecma335.TableMask.GenericParam | System.Reflection.Metadata.Ecma335.TableMask.MethodSpec | System.Reflection.Metadata.Ecma335.TableMask.GenericParamConstraint | System.Reflection.Metadata.Ecma335.TableMask.Document | System.Reflection.Metadata.Ecma335.TableMask.LocalScope | System.Reflection.Metadata.Ecma335.TableMask.LocalVariable | System.Reflection.Metadata.Ecma335.TableMask.LocalConstant | System.Reflection.Metadata.Ecma335.TableMask.ImportScope;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static EntityHandle ConvertToHandle(uint taggedReference)
		{
			return default(EntityHandle);
		}

		internal static uint ConvertToTag(EntityHandle handle)
		{
			return 0u;
		}
	}
}
