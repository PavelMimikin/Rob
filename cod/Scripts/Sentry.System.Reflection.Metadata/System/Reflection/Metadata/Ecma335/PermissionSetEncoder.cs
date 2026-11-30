using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct PermissionSetEncoder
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

		public PermissionSetEncoder(BlobBuilder builder)
		{
			_003CBuilder_003Ek__BackingField = null;
		}

		[NullableContext(0)]
		public PermissionSetEncoder AddPermission([Nullable(1)] string typeName, System.Collections.Immutable.ImmutableArray<byte> encodedArguments)
		{
			return default(PermissionSetEncoder);
		}

		public PermissionSetEncoder AddPermission(string typeName, BlobBuilder encodedArguments)
		{
			return default(PermissionSetEncoder);
		}
	}
}
