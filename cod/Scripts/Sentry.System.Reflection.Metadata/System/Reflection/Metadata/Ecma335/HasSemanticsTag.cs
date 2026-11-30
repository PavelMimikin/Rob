using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	internal static class HasSemanticsTag
	{
		internal const int NumberOfBits = 1;

		internal const int LargeRowSize = 32768;

		internal const uint Event = 0u;

		internal const uint Property = 1u;

		internal const uint TagMask = 1u;

		internal const System.Reflection.Metadata.Ecma335.TableMask TablesReferenced = System.Reflection.Metadata.Ecma335.TableMask.Event | System.Reflection.Metadata.Ecma335.TableMask.Property;

		internal const uint TagToTokenTypeByteVector = 5908u;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static EntityHandle ConvertToHandle(uint hasSemantic)
		{
			return default(EntityHandle);
		}

		internal static uint ConvertEventHandleToTag(EventDefinitionHandle eventDef)
		{
			return 0u;
		}

		internal static uint ConvertPropertyHandleToTag(PropertyDefinitionHandle propertyDef)
		{
			return 0u;
		}
	}
}
