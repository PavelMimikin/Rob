using System.Collections.Immutable;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct PermissionSetEncoder
{
	public BlobBuilder Builder { get; } = null;

	public PermissionSetEncoder(BlobBuilder builder)
	{
	}

	public PermissionSetEncoder AddPermission(string typeName, ImmutableArray<byte> encodedArguments)
	{
		return default;
	}

	public PermissionSetEncoder AddPermission(string typeName, BlobBuilder encodedArguments)
	{
		return default;
	}
}
