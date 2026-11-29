using System;
using System.Collections.Generic;
using System.Reflection;

namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
public class UMMetadataAttribute : Attribute
{
	private static readonly Dictionary<string, object> empty;

	public string Key { get; }

	public object Value { get; }

	internal static IReadOnlyDictionary<string, object> Empty => null;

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
