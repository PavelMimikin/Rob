namespace System.Reflection.Metadata.Ecma335;

internal readonly struct MethodBodyStreamEncoder
{
	public readonly struct MethodBody
	{
		public int Offset { get; } = 0;

		public Blob Instructions { get; } = default;

		public ExceptionRegionEncoder ExceptionRegions { get; } = default;

		internal MethodBody(int bodyOffset, Blob instructions, ExceptionRegionEncoder exceptionRegions)
		{
		}
	}

	public BlobBuilder Builder { get; } = null;

	public MethodBodyStreamEncoder(BlobBuilder builder)
	{
	}

	public MethodBody AddMethodBody(int codeSize, int maxStack, int exceptionRegionCount, bool hasSmallExceptionRegions, StandaloneSignatureHandle localVariablesSignature, MethodBodyAttributes attributes)
	{
		return default;
	}

	public MethodBody AddMethodBody(int codeSize, int maxStack = 8, int exceptionRegionCount = 0, bool hasSmallExceptionRegions = true, StandaloneSignatureHandle localVariablesSignature = default(StandaloneSignatureHandle), MethodBodyAttributes attributes = MethodBodyAttributes.InitLocals, bool hasDynamicStackAllocation = false)
	{
		return default;
	}

	public int AddMethodBody(InstructionEncoder instructionEncoder, int maxStack, StandaloneSignatureHandle localVariablesSignature, MethodBodyAttributes attributes)
	{
		return 0;
	}

	public int AddMethodBody(InstructionEncoder instructionEncoder, int maxStack = 8, StandaloneSignatureHandle localVariablesSignature = default(StandaloneSignatureHandle), MethodBodyAttributes attributes = MethodBodyAttributes.InitLocals, bool hasDynamicStackAllocation = false)
	{
		return 0;
	}

	private int SerializeHeader(int codeSize, ushort maxStack, int exceptionRegionCount, MethodBodyAttributes attributes, StandaloneSignatureHandle localVariablesSignature, bool hasDynamicStackAllocation)
	{
		return 0;
	}
}
