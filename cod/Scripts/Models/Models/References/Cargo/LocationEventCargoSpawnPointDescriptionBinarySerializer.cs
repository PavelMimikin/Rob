using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Cargo
{
	public static class LocationEventCargoSpawnPointDescriptionBinarySerializer
	{
		public static void WriteLocationEventCargoSpawnPointDescription(this IBinaryWriteStream stream0, LocationEventCargoSpawnPointDescription value)
		{
		}

		public static bool TryReadLocationEventCargoSpawnPointDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, out LocationEventCargoSpawnPointDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
