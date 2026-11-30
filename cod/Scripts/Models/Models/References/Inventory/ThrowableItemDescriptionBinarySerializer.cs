using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Grenade;

namespace Models.References.Inventory
{
	public static class ThrowableItemDescriptionBinarySerializer
	{
		public static void WriteThrowableItemDescription(this IBinaryWriteStream stream0, ThrowableItemDescription value)
		{
		}

		public static bool TryReadThrowableItemDescription(this IBinaryReadStream stream0, ReadOnlyEnum<GrenadeDescription> GrenadeDescriptionEnum, ReadOnlyEnum<ThrowableItemTypeDescription> ThrowableItemTypeDescriptionEnum, out ThrowableItemDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
