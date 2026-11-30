using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	internal static class HasConstantTag
	{
		internal const int NumberOfBits = 2;

		internal const int LargeRowSize = 16384;

		internal const uint Field = 0u;

		internal const uint Param = 1u;

		internal const uint Property = 2u;

		internal const uint TagMask = 3u;

		internal const System.Reflection.Metadata.Ecma335.TableMask TablesReferenced = System.Reflection.Metadata.Ecma335.TableMask.Field | System.Reflection.Metadata.Ecma335.TableMask.Param | System.Reflection.Metadata.Ecma335.TableMask.Property;

		internal const uint TagToTokenTypeByteVector = 1509380u;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static EntityHandle ConvertToHandle(uint hasConstant)
		{
			return default(EntityHandle);
		}

		internal static uint ConvertToTag(EntityHandle token)
		{
			return 0u;
		}
	}
}
