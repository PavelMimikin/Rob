using System.Collections.Generic;

namespace System.Reflection.Metadata;

internal sealed class HandleComparer : IEqualityComparer<Handle>, IComparer<Handle>, IEqualityComparer<EntityHandle>, IComparer<EntityHandle>
{
	private static readonly HandleComparer s_default;

	public static HandleComparer Default => null;

	private HandleComparer()
	{
	}

	public bool Equals(Handle x, Handle y)
	{
		return false;
	}

	public bool Equals(EntityHandle x, EntityHandle y)
	{
		return false;
	}

	public int GetHashCode(Handle obj)
	{
		return 0;
	}

	public int GetHashCode(EntityHandle obj)
	{
		return 0;
	}

	public int Compare(Handle x, Handle y)
	{
		return 0;
	}

	public int Compare(EntityHandle x, EntityHandle y)
	{
		return 0;
	}
}
