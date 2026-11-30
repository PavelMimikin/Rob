using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct SignatureTypeEncoder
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

		public SignatureTypeEncoder(BlobBuilder builder)
		{
			_003CBuilder_003Ek__BackingField = null;
		}

		private void WriteTypeCode(SignatureTypeCode value)
		{
		}

		private void ClassOrValue(bool isValueType)
		{
		}

		public void Boolean()
		{
		}

		public void Char()
		{
		}

		public void SByte()
		{
		}

		public void Byte()
		{
		}

		public void Int16()
		{
		}

		public void UInt16()
		{
		}

		public void Int32()
		{
		}

		public void UInt32()
		{
		}

		public void Int64()
		{
		}

		public void UInt64()
		{
		}

		public void Single()
		{
		}

		public void Double()
		{
		}

		public void String()
		{
		}

		public void IntPtr()
		{
		}

		public void UIntPtr()
		{
		}

		public void Object()
		{
		}

		public void PrimitiveType(PrimitiveTypeCode type)
		{
		}

		public void Array(out SignatureTypeEncoder elementType, out ArrayShapeEncoder arrayShape)
		{
			elementType = default(SignatureTypeEncoder);
			arrayShape = default(ArrayShapeEncoder);
		}

		public void Array(Action<SignatureTypeEncoder> elementType, Action<ArrayShapeEncoder> arrayShape)
		{
		}

		public void Type(EntityHandle type, bool isValueType)
		{
		}

		public MethodSignatureEncoder FunctionPointer(SignatureCallingConvention convention = SignatureCallingConvention.Default, FunctionPointerAttributes attributes = FunctionPointerAttributes.None, int genericParameterCount = 0)
		{
			return default(MethodSignatureEncoder);
		}

		public GenericTypeArgumentsEncoder GenericInstantiation(EntityHandle genericType, int genericArgumentCount, bool isValueType)
		{
			return default(GenericTypeArgumentsEncoder);
		}

		public void GenericMethodTypeParameter(int parameterIndex)
		{
		}

		public void GenericTypeParameter(int parameterIndex)
		{
		}

		public SignatureTypeEncoder Pointer()
		{
			return default(SignatureTypeEncoder);
		}

		public void VoidPointer()
		{
		}

		public SignatureTypeEncoder SZArray()
		{
			return default(SignatureTypeEncoder);
		}

		public CustomModifiersEncoder CustomModifiers()
		{
			return default(CustomModifiersEncoder);
		}
	}
}
