using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct MethodBodyStreamEncoder
	{
		[NullableContext(0)]
		[IsReadOnly]
		public struct MethodBody
		{
			[CompilerGenerated]
			private readonly int _003COffset_003Ek__BackingField;

			[CompilerGenerated]
			private readonly Blob _003CInstructions_003Ek__BackingField;

			[CompilerGenerated]
			private readonly ExceptionRegionEncoder _003CExceptionRegions_003Ek__BackingField;

			public int Offset
			{
				[CompilerGenerated]
				get
				{
					return _003COffset_003Ek__BackingField;
				}
			}

			public Blob Instructions
			{
				[CompilerGenerated]
				get
				{
					return _003CInstructions_003Ek__BackingField;
				}
			}

			public ExceptionRegionEncoder ExceptionRegions
			{
				[CompilerGenerated]
				get
				{
					return _003CExceptionRegions_003Ek__BackingField;
				}
			}

			internal MethodBody(int bodyOffset, Blob instructions, ExceptionRegionEncoder exceptionRegions)
			{
				_003COffset_003Ek__BackingField = 0;
				_003CInstructions_003Ek__BackingField = default(Blob);
				_003CExceptionRegions_003Ek__BackingField = default(ExceptionRegionEncoder);
			}
		}

		[CompilerGenerated]
		private readonly BlobBuilder _003CBuilder_003Ek__BackingField;

		public BlobBuilder Builder
		{
			[CompilerGenerated]
			get
			{
				return _003CBuilder_003Ek__BackingField;
			}
		}

		public MethodBodyStreamEncoder(BlobBuilder builder)
		{
			_003CBuilder_003Ek__BackingField = null;
		}

		public MethodBody AddMethodBody(int codeSize, int maxStack, int exceptionRegionCount, bool hasSmallExceptionRegions, StandaloneSignatureHandle localVariablesSignature, MethodBodyAttributes attributes)
		{
			return default(MethodBody);
		}

		public MethodBody AddMethodBody(int codeSize, int maxStack = 8, int exceptionRegionCount = 0, bool hasSmallExceptionRegions = true, StandaloneSignatureHandle localVariablesSignature = default(StandaloneSignatureHandle), MethodBodyAttributes attributes = MethodBodyAttributes.InitLocals, bool hasDynamicStackAllocation = false)
		{
			return default(MethodBody);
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
}
