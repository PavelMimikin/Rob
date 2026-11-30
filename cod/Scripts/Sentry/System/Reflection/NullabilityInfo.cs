using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Reflection
{
	[NullableContext(1)]
	[Nullable(0)]
	[ExcludeFromCodeCoverage]
	internal sealed class NullabilityInfo
	{
		[CompilerGenerated]
		private readonly Type _003CType_003Ek__BackingField;

		[Nullable(2)]
		[CompilerGenerated]
		private readonly NullabilityInfo _003CElementType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly NullabilityInfo[] _003CGenericTypeArguments_003Ek__BackingField;

		public Type Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		public NullabilityState ReadState { get; internal set; }

		public NullabilityState WriteState { get; internal set; }

		[Nullable(2)]
		public NullabilityInfo ElementType
		{
			[NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CElementType_003Ek__BackingField;
			}
		}

		public NullabilityInfo[] GenericTypeArguments
		{
			[CompilerGenerated]
			get
			{
				return _003CGenericTypeArguments_003Ek__BackingField;
			}
		}

		internal NullabilityInfo(Type type, NullabilityState readState, NullabilityState writeState, [Nullable(2)] NullabilityInfo elementType, NullabilityInfo[] typeArguments)
		{
		}
	}
}
