using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct MethodTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsParamRefSizeSmall;

		private readonly bool _IsStringHeapRefSizeSmall;

		private readonly bool _IsBlobHeapRefSizeSmall;

		private readonly int _RvaOffset;

		private readonly int _ImplFlagsOffset;

		private readonly int _FlagsOffset;

		private readonly int _NameOffset;

		private readonly int _SignatureOffset;

		private readonly int _ParamListOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal MethodTableReader(int numberOfRows, int paramRefSize, int stringHeapRefSize, int blobHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsParamRefSizeSmall = false;
			_IsStringHeapRefSizeSmall = false;
			_IsBlobHeapRefSizeSmall = false;
			_RvaOffset = 0;
			_ImplFlagsOffset = 0;
			_FlagsOffset = 0;
			_NameOffset = 0;
			_SignatureOffset = 0;
			_ParamListOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal int GetParamStart(int rowId)
		{
			return 0;
		}

		internal System.Reflection.Metadata.BlobHandle GetSignature(System.Reflection.Metadata.MethodDefinitionHandle handle)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		internal int GetRva(System.Reflection.Metadata.MethodDefinitionHandle handle)
		{
			return 0;
		}

		internal StringHandle GetName(System.Reflection.Metadata.MethodDefinitionHandle handle)
		{
			return default(StringHandle);
		}

		internal MethodAttributes GetFlags(System.Reflection.Metadata.MethodDefinitionHandle handle)
		{
			return MethodAttributes.PrivateScope;
		}

		internal MethodImplAttributes GetImplFlags(System.Reflection.Metadata.MethodDefinitionHandle handle)
		{
			return MethodImplAttributes.IL;
		}
	}
}
