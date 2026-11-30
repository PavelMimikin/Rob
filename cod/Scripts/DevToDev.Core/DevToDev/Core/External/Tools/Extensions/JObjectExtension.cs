using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace DevToDev.Core.External.Tools.Extensions
{
	internal static class JObjectExtension
	{
		public static List<string> GetKeys(this JObject json)
		{
			return null;
		}

		public static bool TryGetValue<T>(this JObject json, string key, out T value)
		{
			value = default(T);
			return false;
		}

		public static T TryGetValue<T>(this JObject json, string key, T defaultValue)
		{
			return default(T);
		}

		public static T GetValue<T>(this JObject json, string key)
		{
			return default(T);
		}

		public static T UnsafeGetValue<T>(this JObject json, string key)
		{
			return default(T);
		}

		public static void SafeValueGetter<T>(this JObject jsonObject, string json, string key, Action<T> onResult)
		{
		}

		public static void AddIfValueNotDefault(this JObject json, string key, long value)
		{
		}

		public static void AddIfValueNotDefault(this JObject json, string key, long? value)
		{
		}

		public static void AddIfValueNotDefault(this JObject json, string key, double value)
		{
		}

		public static void AddIfValueNotNullOrEmpty(this JObject json, string key, string value)
		{
		}

		public static void AddIfValueNotNull(this JObject json, string key, double? value)
		{
		}

		public static void AddIfValueNotNull(this JObject json, string key, long? value)
		{
		}

		public static void AddIfValueNotNull(this JObject json, string key, bool? value)
		{
		}

		public static void AddIfValueNotNull(this JObject json, string key, JObject value)
		{
		}

		public static void AddBoxedPrimitive(this JObject json, string key, object value)
		{
		}

		public static void AddAsElementOfArrayIfNotNullOrEmpty(this JObject json, string key, string value)
		{
		}

		public static bool TryGetBoxedPrimitiveValue(this JObject json, string key, out object result)
		{
			result = null;
			return false;
		}

		public static bool TryGetBoxedPrimitiveValue(this JToken token, out object result)
		{
			result = null;
			return false;
		}
	}
}
