using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class ILReader
	{
		private static OpCode[] singleByteOpCode;

		private static OpCode[] doubleByteOpCode;

		private readonly byte[] _cil;

		private int ptr;

		public OpCode OpCode { get; private set; }

		public int MetadataToken { get; private set; }

		[Nullable(2)]
		[field: Nullable(2)]
		public MemberInfo Operand
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			private set;
		}

		public ILReader(byte[] cil)
		{
		}

		public bool Read(MethodBase methodInfo)
		{
			return false;
		}

		private OpCode ReadOpCode()
		{
			return default(OpCode);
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
}
