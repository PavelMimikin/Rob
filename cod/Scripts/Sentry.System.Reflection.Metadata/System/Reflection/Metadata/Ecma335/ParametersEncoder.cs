using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct ParametersEncoder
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

		public ParametersEncoder(BlobBuilder builder, bool hasVarArgs = false)
		{
			_003CBuilder_003Ek__BackingField = null;
			_003CHasVarArgs_003Ek__BackingField = false;
		}

		public ParameterTypeEncoder AddParameter()
		{
			return default(ParameterTypeEncoder);
		}

		public ParametersEncoder StartVarArgs()
		{
			return default(ParametersEncoder);
		}
	}
}
