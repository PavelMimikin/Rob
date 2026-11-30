using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Cargo;

namespace Models.References.Inventory
{
	public static class CumulativeCargoDescriptionBinarySerializer
	{
		public static void WriteCumulativeCargoDescription(this IBinaryWriteStream stream0, CumulativeCargoDescription value)
		{
		}

		public static bool TryReadCumulativeCargoDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, out CumulativeCargoDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
