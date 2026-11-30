using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct InstructionEncoder
	{
		[CompilerGenerated]
		private readonly BlobBuilder _003CCodeBuilder_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ControlFlowBuilder _003CControlFlowBuilder_003Ek__BackingField;

		public BlobBuilder CodeBuilder
		{
			[CompilerGenerated]
			get
			{
				return _003CCodeBuilder_003Ek__BackingField;
			}
		}

		[Nullable(2)]
		public ControlFlowBuilder ControlFlowBuilder
		{
			[NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CControlFlowBuilder_003Ek__BackingField;
			}
		}

		public int Offset
		{
			get
			{
				return 0;
			}
		}

		public InstructionEncoder(BlobBuilder codeBuilder, [Nullable(2)] ControlFlowBuilder controlFlowBuilder = null)
		{
			_003CCodeBuilder_003Ek__BackingField = null;
			_003CControlFlowBuilder_003Ek__BackingField = null;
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

		public void Call(System.Reflection.Metadata.MethodDefinitionHandle methodHandle)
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
			return default(LabelHandle);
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
}
