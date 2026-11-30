using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	internal static class HasFieldMarshalTag
	{
		internal const int NumberOfBits = 1;

		internal const int LargeRowSize = 32768;

		internal const uint Field = 0u;

		internal const uint Param = 1u;

		internal const uint TagMask = 1u;

		internal const System.Reflection.Metadata.Ecma335.TableMask TablesReferenced = System.Reflection.Metadata.Ecma335.TableMask.Field | System.Reflection.Metadata.Ecma335.TableMask.Param;

		internal const uint TagToTokenTypeByteVector = 2052u;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static EntityHandle ConvertToHandle(uint hasFieldMarshal)
		{
			return default(EntityHandle);
		}

		internal static uint ConvertToTag(EntityHandle handle)
		{
			return 0u;
		}
	}
}
