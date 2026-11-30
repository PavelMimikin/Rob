using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Framework.Core.Identified;

namespace Core
{
	public static class PropertySetIdentified<TData> where TData : Identified
	{
		private static readonly TData[] _properties;

		private static readonly string _containerClassName;

		[CompilerGenerated]
		private static readonly string[] _003CIDs_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly string[] _003CNames_003Ek__BackingField;

		public static IReadOnlyList<TData> Properties
		{
			get
			{
				return null;
			}
		}

		public static string[] IDs
		{
			[CompilerGenerated]
			get
			{
				return _003CIDs_003Ek__BackingField;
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

		static PropertySetIdentified()
		{
		}

		private static List<MemberInfo> CollectMembers(Type containerType, Type dataType)
		{
			return null;
		}

		public static string PropertyName(TData value)
		{
			return null;
		}

		public static string PropertyNameOrNull(TData value)
		{
			return null;
		}

		public static string PropertyNameOrNull(string id)
		{
			return null;
		}

		public static string PropertyName(string id)
		{
			return null;
		}

		public static string NameOf(string id)
		{
			return null;
		}

		public static int IndexOf(string id)
		{
			return 0;
		}

		public static TData Property(string id)
		{
			return null;
		}

		public static TData PropertyOrDefault(string id)
		{
			return null;
		}

		public static bool TryGetProperty(string id, out TData result)
		{
			result = null;
			return false;
		}
	}
	public static class PropertySetIdentified
	{
		private static readonly MethodInfo _getIdsMethod;

		static PropertySetIdentified()
		{
		}

		public static T Property<T>(IdentifiedProperty<T> identified) where T : Identified
		{
			return null;
		}

		public static string[] GetIDs(Type T)
		{
			return null;
		}

		private static string[] GetIDsGeneric<T>() where T : Identified
		{
			return null;
		}
	}
}
