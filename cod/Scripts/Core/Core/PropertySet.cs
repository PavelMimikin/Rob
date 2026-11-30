using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Core
{
	public static class PropertySet<TData>
	{
		private static readonly TData[] _properties;

		private static readonly string _containerClassName;

		[CompilerGenerated]
		private static readonly string[] _003CNames_003Ek__BackingField;

		public static IReadOnlyList<TData> Properties
		{
			get
			{
				return null;
			}
		}

		public static string[] Names
		{
			[CompilerGenerated]
			get
			{
				return _003CNames_003Ek__BackingField;
			}
		}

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
			return default(TData);
		}
	}
	public static class PropertySet
	{
		public static bool IsReferringToBackingField(PropertyInfo propertyInfo)
		{
			return false;
		}
	}
}
