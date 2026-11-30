using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.Utils.Data
{
	public static class ReferenceDataExtension
	{
		public static void WriteReference<T>(this IBinaryWriteStream stream, ReadOnlyEnum<T> @enum, T value) where T : class, IEnumItem
		{
		}

		public static bool TryReadReference<T>(this IBinaryReadStream stream, ReadOnlyEnum<T> @enum, out T value) where T : class, IEnumItem
		{
			value = null;
			return false;
		}

		public static void WriteNullableReference<T>(this IBinaryWriteStream stream, ReadOnlyEnum<T> @enum, T value) where T : class, IEnumItem
		{
		}

		public static bool TryReadNullableReference<T>(this IBinaryReadStream stream, ReadOnlyEnum<T> @enum, out T value) where T : class, IEnumItem
		{
			value = null;
			return false;
		}
	}
}
