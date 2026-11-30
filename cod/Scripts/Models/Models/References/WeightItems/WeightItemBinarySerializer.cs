using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.WeightItems
{
	public static class WeightItemBinarySerializer
	{
		public static void WriteWeightItem<T>(this IBinaryWriteStream stream0, WeightItem<T> value) where T : class, IEnumItem
		{
		}

		public static bool TryReadWeightItem<T>(this IBinaryReadStream stream0, ReadOnlyEnum<T> TEnum, out WeightItem<T> value0) where T : class, IEnumItem
		{
			value0 = null;
			return false;
		}
	}
}
