using System.Collections.Generic;
using System.Reflection;

namespace Core;

public static class PropertySet<TData>
{
	private static readonly TData[] _properties;

	private static readonly string _containerClassName;

	public static IReadOnlyList<TData> Properties => null;

	public static string[] Names { get; }

	static PropertySet()
	{
	}

	public static void ValidateIndex(ref int index)
	{
	}

	public static int IndexOf(TData item)
	{
		return 0;
	}

	public static string NameOf(int index)
	{
		return null;
	}

	public static string ShortNameOf(int index)
	{
		return null;
	}

	public static string NameOf(TData item)
	{
		return null;
	}

	public static string ShortNameOf(TData item)
	{
		return null;
	}

	public static TData Property(string name)
	{
		return default;
	}
}
public static class PropertySet
{
	public static bool IsReferringToBackingField(PropertyInfo propertyInfo)
	{
		return false;
	}
}
