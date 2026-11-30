using Framework.Core.BinaryStream;

namespace Models.References.Building
{
	public static class BuildingConfigBinarySerializer
	{
		public static void WriteBuildingConfig(this IBinaryWriteStream stream0, BuildingConfig value)
		{
		}

		public static bool TryReadBuildingConfig(this IBinaryReadStream stream0, out BuildingConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
