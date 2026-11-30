using System;
using System.Reflection;

namespace Tripolygon.UModeler.Models
{
	public static class AttributeUtility
	{
		public static bool GetBrowsable(Type type)
		{
			return false;
		}

		public static bool GetBrowsable(MemberInfo memberInfo)
		{
			return false;
		}

		public static string GetDescription(Type type)
		{
			return null;
		}

		public static string GetDescription(MemberInfo memberInfo)
		{
			return null;
		}

		public static string GetDisplayName(Type type, string defaultName)
		{
			return null;
		}

		public static string GetDisplayName(Type type, string defaultName, bool withSpace)
		{
			return null;
		}

		public static string GetDisplayName(MemberInfo memberInfo, string defaultName)
		{
			return null;
		}

		public static string GetDisplayName(MemberInfo memberInfo, string defaultName, bool withSpace)
		{
			return null;
		}

		public static string GetMultilineDisplayName(Type type, string displayName)
		{
			return null;
		}

		public static string GetMultilineDisplayName(MemberInfo memberInfo, string displayName)
		{
			return null;
		}

		public static string ToDisplayName(string name)
		{
			return null;
		}
	}
}
