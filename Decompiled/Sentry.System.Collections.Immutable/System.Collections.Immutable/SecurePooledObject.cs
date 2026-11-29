using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable;

internal class SecurePooledObject<T>
{
	private readonly T _value;

	private int _owner;

	internal int Owner
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	internal SecurePooledObject(T newValue)
	{
	}

	internal T Use<TCaller>(ref TCaller caller) where TCaller : struct, ISecurePooledObjectUser
	{
		return default;
	}

	internal bool TryUse<TCaller>(ref TCaller caller, [MaybeNullWhen(false)] out T value) where TCaller : struct, ISecurePooledObjectUser
	{
		value = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal bool IsOwned<TCaller>(ref TCaller caller) where TCaller : struct, ISecurePooledObjectUser
	{
		return false;
	}
}
