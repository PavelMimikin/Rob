namespace System.Reflection.Metadata.Ecma335;

internal readonly struct InstructionEncoder
{
	public BlobBuilder CodeBuilder { get; } = null;

	public ControlFlowBuilder? ControlFlowBuilder { get; } = null;

	public int Offset => 0;

	public InstructionEncoder(BlobBuilder codeBuilder, ControlFlowBuilder? controlFlowBuilder = null)
	{
	}

	public void OpCode(ILOpCode code)
	{
	}

	public void Token(EntityHandle handle)
	{
	}

	public void Token(int token)
	{
	}

	public void LoadString(UserStringHandle handle)
	{
	}

	public void Call(EntityHandle methodHandle)
	{
	}

	public void Call(MethodDefinitionHandle methodHandle)
	{
	}

	public void Call(MethodSpecificationHandle methodHandle)
	{
	}

	public void Call(MemberReferenceHandle methodHandle)
	{
	}

	public void CallIndirect(StandaloneSignatureHandle signature)
	{
	}

	public void LoadConstantI4(int value)
	{
	}

	public void LoadConstantI8(long value)
	{
	}

	public void LoadConstantR4(float value)
	{
	}

	public void LoadConstantR8(double value)
	{
	}

	public void LoadLocal(int slotIndex)
	{
	}

	public void StoreLocal(int slotIndex)
	{
	}

	public void LoadLocalAddress(int slotIndex)
	{
	}

	public void LoadArgument(int argumentIndex)
	{
	}

	public void LoadArgumentAddress(int argumentIndex)
	{
	}

	public void StoreArgument(int argumentIndex)
	{
	}

	public LabelHandle DefineLabel()
	{
		return default;
	}

	public void Branch(ILOpCode code, LabelHandle label)
	{
	}

	public void MarkLabel(LabelHandle label)
	{
	}

	private ControlFlowBuilder GetBranchBuilder()
	{
		return null;
	}
}
