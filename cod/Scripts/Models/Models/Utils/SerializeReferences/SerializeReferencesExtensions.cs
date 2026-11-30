using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Unity.Collections;
using Unity.Mathematics;

namespace Models.Utils.SerializeReferences
{
	public static class SerializeReferencesExtensions
	{
		public delegate void ItemWriteDelegate<in T>(IBinaryWriteStream stream, T value);

		public delegate bool ItemReadDelegate<T>(IBinaryReadStream stream, out T value);

		public static void WriteEnum<T>(this IBinaryWriteStream stream, ReadOnlyEnum<T> @enum, ItemWriteDelegate<T> writeFunc) where T : class, IEnumItem
		{
		}

		public static bool TryReadEnum<T>(this IBinaryReadStream stream, Enum<T> @enum, ItemReadDelegate<T> readFunc) where T : class, IEnumItem
		{
			return false;
		}

		public static void WriteEnumItem<T>(this IBinaryWriteStream stream, T item) where T : class, IEnumItem
		{
		}

		public static bool TryReadEnumItemFunc<T>(this IBinaryReadStream stream, ReadOnlyEnum<T> @enum, out Func<T> itemFunc) where T : class, IEnumItem
		{
			itemFunc = null;
			return false;
		}

		public static bool TryReadEnumItem<T>(this IBinaryReadStream stream, ReadOnlyEnum<T> @enum, out T item) where T : class, IEnumItem
		{
			item = null;
			return false;
		}

		public static void WriteArray<T>(this IBinaryWriteStream stream, T[] array, ItemWriteDelegate<T> writeFunc)
		{
		}

		public static bool TryReadArray<T>(this IBinaryReadStream stream, out T[] array, ItemReadDelegate<T> readFunc)
		{
			array = null;
			return false;
		}

		public static void WriteList<T>(this IBinaryWriteStream stream, IReadOnlyList<T> list, ItemWriteDelegate<T> writeFunc)
		{
		}

		public static bool TryReadList<T>(this IBinaryReadStream stream, out IReadOnlyList<T> resultList, ItemReadDelegate<T> readFunc)
		{
			resultList = null;
			return false;
		}

		public static bool TryReadList<T>(this IBinaryReadStream stream, out IList<T> resultList, ItemReadDelegate<T> readFunc)
		{
			resultList = null;
			return false;
		}

		public static bool TryReadList<T>(this IBinaryReadStream stream, out List<T> resultList, ItemReadDelegate<T> readFunc)
		{
			resultList = null;
			return false;
		}

		public static void WriteDictionary<TKey, TValue>(this IBinaryWriteStream stream, IReadOnlyDictionary<TKey, TValue> dictionary, ItemWriteDelegate<TKey> writeKeyFunc, ItemWriteDelegate<TValue> writeValueFunc)
		{
		}

		public static bool TryReadDictionary<TKey, TValue>(this IBinaryReadStream stream, out IDictionary<TKey, TValue> resultDictionary, ItemReadDelegate<TKey> readKeyFunc, ItemReadDelegate<TValue> readValueFunc)
		{
			resultDictionary = null;
			return false;
		}

		public static bool TryReadDictionary<TKey, TValue>(this IBinaryReadStream stream, out IReadOnlyDictionary<TKey, TValue> resultDictionary, ItemReadDelegate<TKey> readKeyFunc, ItemReadDelegate<TValue> readValueFunc)
		{
			resultDictionary = null;
			return false;
		}

		public static bool TryReadDictionary<TKey, TValue>(this IBinaryReadStream stream, out Dictionary<TKey, TValue> resultDictionary, ItemReadDelegate<TKey> readKeyFunc, ItemReadDelegate<TValue> readValueFunc)
		{
			resultDictionary = null;
			return false;
		}

		public static void WriteHashSet<T>(this IBinaryWriteStream stream, HashSet<T> set, ItemWriteDelegate<T> writeFunc)
		{
		}

		public static bool TryReadHashSet<T>(this IBinaryReadStream stream, out HashSet<T> resultSet, ItemReadDelegate<T> readFunc)
		{
			resultSet = null;
			return false;
		}

		public static void Writefloat3(this IBinaryWriteStream stream, float3 value)
		{
		}

		public static bool TryReadfloat3(this IBinaryReadStream stream, out float3 value)
		{
			value = default(float3);
			return false;
		}

		public static void WriteNativeArray<T>(this IBinaryWriteStream stream, NativeArray<T> array, ItemWriteDelegate<T> writeFunc) where T : struct
		{
		}

		public static bool TryReadNativeArray<T>(this IBinaryReadStream stream, out NativeArray<T> array, ItemReadDelegate<T> readFunc) where T : struct
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			array = default(NativeArray<T>);
			return false;
		}
	}
}
