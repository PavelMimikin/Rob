using System.Collections.Immutable;
using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	internal sealed class MethodBodyBlock
	{
		private readonly System.Reflection.Internal.MemoryBlock _il;

		private readonly int _size;

		private readonly ushort _maxStack;

		private readonly bool _localVariablesInitialized;

		private readonly StandaloneSignatureHandle _localSignature;

		private readonly System.Collections.Immutable.ImmutableArray<ExceptionRegion> _exceptionRegions;

		private const byte ILTinyFormat = 2;

		private const byte ILFatFormat = 3;

		private const byte ILFormatMask = 3;

		private const int ILTinyFormatSizeShift = 2;

		private const byte ILMoreSects = 8;

		private const byte ILInitLocals = 16;

		private const byte ILFatFormatHeaderSize = 3;

		private const int ILFatFormatHeaderSizeShift = 4;

		private const byte SectEHTable = 1;

		private const byte SectFatFormat = 64;

		public int Size
		{
			get
			{
				return 0;
			}
		}

		public int MaxStack
		{
			get
			{
				return 0;
			}
		}

		public bool LocalVariablesInitialized
		{
			get
			{
				return false;
			}
		}

		public StandaloneSignatureHandle LocalSignature
		{
			get
			{
				return default(StandaloneSignatureHandle);
			}
		}

		public System.Collections.Immutable.ImmutableArray<ExceptionRegion> ExceptionRegions
		{
			get
			{
				return default(System.Collections.Immutable.ImmutableArray<ExceptionRegion>);
			}
		}

		private MethodBodyBlock(bool localVariablesInitialized, ushort maxStack, StandaloneSignatureHandle localSignatureHandle, System.Reflection.Internal.MemoryBlock il, System.Collections.Immutable.ImmutableArray<ExceptionRegion> exceptionRegions, int size)
		{
		}

		[NullableContext(2)]
		public byte[] GetILBytes()
		{
			return null;
		}

		public System.Collections.Immutable.ImmutableArray<byte> GetILContent()
		{
			return default(System.Collections.Immutable.ImmutableArray<byte>);
		}

		public System.Reflection.Metadata.BlobReader GetILReader()
		{
			return default(System.Reflection.Metadata.BlobReader);
		}

		[NullableContext(1)]
		public static MethodBodyBlock Create(System.Reflection.Metadata.BlobReader reader)
		{
			return null;
		}

		private static System.Collections.Immutable.ImmutableArray<ExceptionRegion> ReadSmallExceptionHandlers(ref System.Reflection.Metadata.BlobReader memReader, int count)
		{
			return default(System.Collections.Immutable.ImmutableArray<ExceptionRegion>);
		}

		private static System.Collections.Immutable.ImmutableArray<ExceptionRegion> ReadFatExceptionHandlers(ref System.Reflection.Metadata.BlobReader memReader, int count)
		{
			return default(System.Collections.Immutable.ImmutableArray<ExceptionRegion>);
		}
	}
}
