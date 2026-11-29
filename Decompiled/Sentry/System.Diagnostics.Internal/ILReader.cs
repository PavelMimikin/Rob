using System.Reflection;
using System.Reflection.Emit;

namespace System.Diagnostics.Internal;

internal class ILReader
{
	private static OpCode[] singleByteOpCode;

	private static OpCode[] doubleByteOpCode;

	private readonly byte[] _cil;

	private int ptr;

	public OpCode OpCode { get; private set; }

	public int MetadataToken { get; private set; }

	public MemberInfo? Operand { get; private set; }

	public ILReader(byte[] cil)
	{
	}

	public bool Read(MethodBase methodInfo)
	{
		return false;
	}

	private OpCode ReadOpCode()
	{
		return default;
	}

	private MemberInfo ReadOperand(OpCode code, MethodBase methodInfo)
	{
		return null;
	}

	private byte ReadByte()
	{
		return 0;
	}

	private int ReadInt()
	{
		return 0;
	}

	static ILReader()
	{
	}

	private static FieldInfo[] GetOpCodeFields()
	{
		return null;
	}
}
