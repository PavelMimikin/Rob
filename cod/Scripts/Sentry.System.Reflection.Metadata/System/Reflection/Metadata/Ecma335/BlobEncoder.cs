using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct BlobEncoder
	{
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

		public BlobEncoder(BlobBuilder builder)
		{
			_003CBuilder_003Ek__BackingField = null;
		}

		public SignatureTypeEncoder FieldSignature()
		{
			return default(SignatureTypeEncoder);
		}

		public GenericTypeArgumentsEncoder MethodSpecificationSignature(int genericArgumentCount)
		{
			return default(GenericTypeArgumentsEncoder);
		}

		public MethodSignatureEncoder MethodSignature(SignatureCallingConvention convention = SignatureCallingConvention.Default, int genericParameterCount = 0, bool isInstanceMethod = false)
		{
			return default(MethodSignatureEncoder);
		}

		public MethodSignatureEncoder PropertySignature(bool isInstanceProperty = false)
		{
			return default(MethodSignatureEncoder);
		}

		public void CustomAttributeSignature(out FixedArgumentsEncoder fixedArguments, out CustomAttributeNamedArgumentsEncoder namedArguments)
		{
			fixedArguments = default(FixedArgumentsEncoder);
			namedArguments = default(CustomAttributeNamedArgumentsEncoder);
		}

		public void CustomAttributeSignature(Action<FixedArgumentsEncoder> fixedArguments, Action<CustomAttributeNamedArgumentsEncoder> namedArguments)
		{
		}

		public LocalVariablesEncoder LocalVariableSignature(int variableCount)
		{
			return default(LocalVariablesEncoder);
		}

		public SignatureTypeEncoder TypeSpecificationSignature()
		{
			return default(SignatureTypeEncoder);
		}

		public PermissionSetEncoder PermissionSetBlob(int attributeCount)
		{
			return default(PermissionSetEncoder);
		}

		public NamedArgumentsEncoder PermissionSetArguments(int argumentCount)
		{
			return default(NamedArgumentsEncoder);
		}
	}
}
