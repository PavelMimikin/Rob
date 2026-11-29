using System.Collections.Immutable;
using System.Reflection.Internal;

namespace System.Reflection.Metadata;

internal sealed class MethodBodyBlock
{
	private readonly MemoryBlock _il;

	private readonly int _size;

	private readonly ushort _maxStack;

	private readonly bool _localVariablesInitialized;

	private readonly StandaloneSignatureHandle _localSignature;

	private readonly ImmutableArray<ExceptionRegion> _exceptionRegions;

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

	public int Size => 0;

	public int MaxStack => 0;

	public bool LocalVariablesInitialized => false;

	public StandaloneSignatureHandle LocalSignature => default;

	public ImmutableArray<ExceptionRegion> ExceptionRegions => default;

	private MethodBodyBlock(bool localVariablesInitialized, ushort maxStack, StandaloneSignatureHandle localSignatureHandle, MemoryBlock il, ImmutableArray<ExceptionRegion> exceptionRegions, int size)
	{
	}

	public byte[]? GetILBytes()
	{
		return null;
	}

	public ImmutableArray<byte> GetILContent()
	{
		return default;
	}

	public BlobReader GetILReader()
	{
		return default;
	}

	public static MethodBodyBlock Create(BlobReader reader)
	{
		return null;
	}

	private static ImmutableArray<ExceptionRegion> ReadSmallExceptionHandlers(ref BlobReader memReader, int count)
	{
		return default;
	}

	private static ImmutableArray<ExceptionRegion> ReadFatExceptionHandlers(ref BlobReader memReader, int count)
	{
		return default;
	}
}
