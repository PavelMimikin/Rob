using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
	public class UMMetadataAttribute : Attribute
	{
		private static readonly Dictionary<string, object> empty;

		[CompilerGenerated]
		private readonly string _003CKey_003Ek__BackingField;

		[CompilerGenerated]
		private readonly object _003CValue_003Ek__BackingField;

		public string Key
		{
			[CompilerGenerated]
			get
			{
				return _003CKey_003Ek__BackingField;
			}
		}

		public object Value
		{
			[CompilerGenerated]
			get
			{
				return _003CValue_003Ek__BackingField;
			}
		}

		internal static IReadOnlyDictionary<string, object> Empty
		{
			get
			{
				return null;
			}
		}

		public UMMetadataAttribute(string key, object value)
		{
		}

		public static IReadOnlyDictionary<string, object> GetMetadata(Type type)
		{
			return null;
		}

		public static IReadOnlyDictionary<string, object> GetMetadata(MemberInfo memberInfo)
		{
			return null;
		}

		public static IReadOnlyDictionary<string, object> Merge(IReadOnlyDictionary<string, object> metadata1, IReadOnlyDictionary<string, object> metadata2)
		{
			return null;
		}
	}
}
