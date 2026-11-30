using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Realm
{
	public static class SectorNeighboursWithParamsBinarySerializer
	{
		public static void WriteSectorNeighboursWithParams(this IBinaryWriteStream stream0, SectorNeighboursWithParams value)
		{
		}

		public static bool TryReadSectorNeighboursWithParams(this IBinaryReadStream stream0, ReadOnlyEnum<SectorDescription> SectorDescriptionEnum, out SectorNeighboursWithParams value0)
		{
			value0 = null;
			return false;
		}
	}
}
