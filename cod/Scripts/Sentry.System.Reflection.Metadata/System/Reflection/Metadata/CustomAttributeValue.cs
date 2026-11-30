using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct CustomAttributeValue<TType>
	{
		[CompilerGenerated]
		private readonly System.Collections.Immutable.ImmutableArray<CustomAttributeTypedArgument<TType>> _003CFixedArguments_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Collections.Immutable.ImmutableArray<CustomAttributeNamedArgument<TType>> _003CNamedArguments_003Ek__BackingField;

		[Nullable(new byte[] { 0, 0, 1 })]
		public System.Collections.Immutable.ImmutableArray<CustomAttributeTypedArgument<TType>> FixedArguments
		{
			[CompilerGenerated]
			get
			{
				return _003CFixedArguments_003Ek__BackingField;
			}
		}

		[Nullable(new byte[] { 0, 0, 1 })]
		public System.Collections.Immutable.ImmutableArray<CustomAttributeNamedArgument<TType>> NamedArguments
		{
			[CompilerGenerated]
			get
			{
				return _003CNamedArguments_003Ek__BackingField;
			}
		}

		public CustomAttributeValue([Nullable(new byte[] { 0, 0, 1 })] System.Collections.Immutable.ImmutableArray<CustomAttributeTypedArgument<TType>> fixedArguments, [Nullable(new byte[] { 0, 0, 1 })] System.Collections.Immutable.ImmutableArray<CustomAttributeNamedArgument<TType>> namedArguments)
		{
			_003CFixedArguments_003Ek__BackingField = default(System.Collections.Immutable.ImmutableArray<CustomAttributeTypedArgument<TType>>);
			_003CNamedArguments_003Ek__BackingField = default(System.Collections.Immutable.ImmutableArray<CustomAttributeNamedArgument<TType>>);
		}
	}
}
