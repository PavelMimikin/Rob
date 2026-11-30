using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.WeightItems
{
	public static class WeightItemsBinarySerializer
	{
		public static void WriteWeightItems<T>(this IBinaryWriteStream stream0, WeightItems<T> value) where T : class, IEnumItem
		{
		}

		public static bool TryReadWeightItems<T>(this IBinaryReadStream stream0, ReadOnlyEnum<T> TEnum, out WeightItems<T> value0) where T : class, IEnumItem
		{
			value0 = null;
			return false;
		}
	}
}
