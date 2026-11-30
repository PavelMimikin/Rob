using System.Runtime.CompilerServices;

namespace System.Reflection
{
	internal sealed class NullabilityInfo
	{
		[CompilerGenerated]
		private readonly Type _003CType_003Ek__BackingField;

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

		public NullabilityInfo ElementType
		{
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

		internal NullabilityInfo(Type type, NullabilityState readState, NullabilityState writeState, NullabilityInfo elementType, NullabilityInfo[] typeArguments)
		{
		}
	}
}
