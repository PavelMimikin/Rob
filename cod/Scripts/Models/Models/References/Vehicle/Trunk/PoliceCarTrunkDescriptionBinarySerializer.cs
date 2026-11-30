using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Vehicle.Trunk
{
	public static class PoliceCarTrunkDescriptionBinarySerializer
	{
		public static void WritePoliceCarTrunkDescription(this IBinaryWriteStream stream0, PoliceCarTrunkDescription value)
		{
		}

		public static bool TryReadPoliceCarTrunkDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CarTrunkDescription> CarTrunkDescriptionEnum, out PoliceCarTrunkDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
