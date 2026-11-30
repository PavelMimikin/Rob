using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	internal static class HasDeclSecurityTag
	{
		internal const int NumberOfBits = 2;

		internal const int LargeRowSize = 16384;

		internal const uint TypeDef = 0u;

		internal const uint MethodDef = 1u;

		internal const uint Assembly = 2u;

		internal const uint TagMask = 3u;

		internal const System.Reflection.Metadata.Ecma335.TableMask TablesReferenced = System.Reflection.Metadata.Ecma335.TableMask.TypeDef | System.Reflection.Metadata.Ecma335.TableMask.MethodDef | System.Reflection.Metadata.Ecma335.TableMask.Assembly;

		internal const uint TagToTokenTypeByteVector = 2098690u;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static EntityHandle ConvertToHandle(uint hasDeclSecurity)
		{
			return default(EntityHandle);
		}

		internal static uint ConvertToTag(EntityHandle handle)
		{
			return 0u;
		}
	}
}
