using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.BuilderLoot;

namespace Models.References.BuildingLoot
{
	public static class BuildingLootConfigBinarySerializer
	{
		public static void WriteBuildingLootConfig(this IBinaryWriteStream stream0, BuildingLootConfig value)
		{
		}

		public static bool TryReadBuildingLootConfig(this IBinaryReadStream stream0, ReadOnlyEnum<BuilderLootDescription> BuilderLootDescriptionEnum, out BuildingLootConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
