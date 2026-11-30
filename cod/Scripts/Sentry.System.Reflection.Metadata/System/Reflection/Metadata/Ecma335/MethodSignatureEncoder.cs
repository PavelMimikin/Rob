using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct MethodSignatureEncoder
	{
		[CompilerGenerated]
		private readonly BlobBuilder _003CBuilder_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasVarArgs_003Ek__BackingField;

		public BlobBuilder Builder
		{
			[CompilerGenerated]
			get
			{
				return _003CBuilder_003Ek__BackingField;
			}
		}

		public bool HasVarArgs
		{
			[CompilerGenerated]
			get
			{
				return _003CHasVarArgs_003Ek__BackingField;
			}
		}

		public MethodSignatureEncoder(BlobBuilder builder, bool hasVarArgs)
		{
			_003CBuilder_003Ek__BackingField = null;
			_003CHasVarArgs_003Ek__BackingField = false;
		}

		public void Parameters(int parameterCount, out ReturnTypeEncoder returnType, out ParametersEncoder parameters)
		{
			returnType = default(ReturnTypeEncoder);
			parameters = default(ParametersEncoder);
		}

		public void Parameters(int parameterCount, Action<ReturnTypeEncoder> returnType, Action<ParametersEncoder> parameters)
		{
		}
	}
}
