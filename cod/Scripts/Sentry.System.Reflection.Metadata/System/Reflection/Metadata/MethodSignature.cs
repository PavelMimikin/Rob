using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct MethodSignature<TType>
	{
		[CompilerGenerated]
		private readonly SignatureHeader _003CHeader_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TType _003CReturnType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRequiredParameterCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CGenericParameterCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Collections.Immutable.ImmutableArray<TType> _003CParameterTypes_003Ek__BackingField;

		public SignatureHeader Header
		{
			[CompilerGenerated]
			get
			{
				return _003CHeader_003Ek__BackingField;
			}
		}

		public TType ReturnType
		{
			[CompilerGenerated]
			get
			{
				return _003CReturnType_003Ek__BackingField;
			}
		}

		public int RequiredParameterCount
		{
			[CompilerGenerated]
			get
			{
				return _003CRequiredParameterCount_003Ek__BackingField;
			}
		}

		public int GenericParameterCount
		{
			[CompilerGenerated]
			get
			{
				return _003CGenericParameterCount_003Ek__BackingField;
			}
		}

		[Nullable(new byte[] { 0, 1 })]
		public System.Collections.Immutable.ImmutableArray<TType> ParameterTypes
		{
			[CompilerGenerated]
			get
			{
				return _003CParameterTypes_003Ek__BackingField;
			}
		}

		public MethodSignature(SignatureHeader header, TType returnType, int requiredParameterCount, int genericParameterCount, [Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<TType> parameterTypes)
		{
			_003CHeader_003Ek__BackingField = default(SignatureHeader);
			_003CReturnType_003Ek__BackingField = default(TType);
			_003CRequiredParameterCount_003Ek__BackingField = 0;
			_003CGenericParameterCount_003Ek__BackingField = 0;
			_003CParameterTypes_003Ek__BackingField = default(System.Collections.Immutable.ImmutableArray<TType>);
		}
	}
}
